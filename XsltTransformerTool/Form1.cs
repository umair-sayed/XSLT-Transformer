using System;
using System.Collections.Generic;
using System.Linq;
using Oracle.ManagedDataAccess.Client;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using Newtonsoft.Json.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace XsltTransformerTool
{
    public partial class Form1 : Form
    {
        private const string DbHostname = "192.168.0.32";
        private const int DbPort = 1521;
        private const string DbServiceNameOrSid = "SBI";

        private const string DbUsername = "SBI_G8_241124";
        private const string DbPassword = "Cr#bune#T";
        private const string privateKey = "92C336F2209922D478F3D46A54E1A2E81068AFCFE13A579711DA8A32474558B7";
        private const string ivKey = "1234567891234567";
        public Form1() => InitializeComponent();

        private void btnTransform_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionQuery3 = @"
select inputxslt from mashupdatasource where datasourceid= :DataSourceId";
                string connectionString = $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={DbHostname})(PORT={DbPort}))(CONNECT_DATA=(SERVICE_NAME={DbServiceNameOrSid})));User Id={DbUsername};Password={DbPassword};";
                string inputxslt = "";

                using (OracleConnection connection = new OracleConnection(connectionString))
                {
                    connection.Open();

                    using (OracleCommand command = new OracleCommand(connectionQuery3, connection))
                    {
                        command.Parameters.Add(new OracleParameter("DataSourceId", txtDataSourceId.Text));

                        using (OracleDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                inputxslt = reader["inputxslt"].ToString();
                            }
                        }
                    }
                    string inputXslt = "";
                    if (txtDataSourceId.Text != "")
                    { inputXslt = inputxslt; }
                    else { inputXslt = txtInputXslt.Text; }
                    
                  
                    var transformer = new XsltTransformerBuilder();

                    string result = transformer.TransformInputXslt(inputXslt);
                    txtOutputXslt.Text = result;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Transformation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public byte[] HexToByteArray(string hex)
        {
            int NumberChars = hex.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            return bytes;
        }
        public string DecryptData(string text)
        {
            var src = Convert.FromBase64String(text);
            var key = HexToByteArray(privateKey);
            var iv = Encoding.UTF8.GetBytes(ivKey);

            using Aes aes = Aes.Create();

            aes.KeySize = 256;
            aes.BlockSize = 128;
            aes.Padding = PaddingMode.PKCS7;
            aes.Mode = CipherMode.CBC;
            aes.Key = key;
            aes.IV = iv;

            using var decrypt = aes.CreateDecryptor();

            var dest = decrypt.TransformFinalBlock(src, 0, src.Length);

            return Encoding.UTF8.GetString(dest);
        }

        public async void btnDecrypt_ClickAsync(object sender, EventArgs e)
        {
            try
            {

                string inputJson = txtDataSourceId.Text;

                string connectionQuery = @"
    SELECT servicelocation 
    FROM mashupwsconnection 
    WHERE connectionid = (
        SELECT connectionid 
        FROM mashupdatasource mp 
        WHERE datasourceid = :DataSourceId
    )";
                string connectionQuery2 = @"
select source from mashupdatasource  where datasourceid= :DataSourceId";
                string connectionString = $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={DbHostname})(PORT={DbPort}))(CONNECT_DATA=(SERVICE_NAME={DbServiceNameOrSid})));User Id={DbUsername};Password={DbPassword};";
                string serviceLocation = "";
                string mashupsource = "";
                using (OracleConnection connection = new OracleConnection(connectionString))
                {
                    connection.Open();

                    using (OracleCommand command = new OracleCommand(connectionQuery, connection))
                    {
                        command.Parameters.Add(new OracleParameter("DataSourceId", inputJson));

                        using (OracleDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                serviceLocation = reader["servicelocation"].ToString();
                            }
                        }
                    }
                    using (OracleCommand command = new OracleCommand(connectionQuery2, connection))
                    {
                        command.Parameters.Add(new OracleParameter("DataSourceId", inputJson));

                        using (OracleDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                mashupsource = reader["source"].ToString();
                            }
                        }
                    }
                }

                string mock_url = serviceLocation + "/" + mashupsource;
                using (var client = new HttpClient())
                {
                    var response = await client.GetAsync(mock_url);

                    if (response.IsSuccessStatusCode)
                    {
                        inputJson = await response.Content.ReadAsStringAsync();
                    }
                }
                string encryptedData = "";
                if (rbXml.Checked)
                {
                    XDocument xmlDoc = XDocument.Parse(inputJson);
                    encryptedData = xmlDoc.Root?.Element("encdata")?.Value;

                    if (string.IsNullOrWhiteSpace(encryptedData))
                        throw new Exception("encdata not found in manually provided XML.");
                }
                else if (rbJson.Checked)
                {
                    JObject jsonInput = JObject.Parse(inputJson);
                    //encryptedData = jsonInput["encdata"]?.ToString();

                    var encDataToken = jsonInput.Descendants()
                     .OfType<JProperty>()
                     .FirstOrDefault(p => p.Name == "encdata");

                     encryptedData = encDataToken?.Value?.ToString();

                    if (string.IsNullOrWhiteSpace(encryptedData))
                        throw new Exception("encdata not found in manually provided JSON.");
                }
                else
                {
                    MessageBox.Show("Please select either 'XML' or 'JSON' for the manual input content.", "Input Type Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(encryptedData))
                    throw new Exception("encdata not found in JSON.");

                string decryptedJson = DecryptData(encryptedData);

                string baseXslt = txtInputXslt.Text;
                var transformer = new XsltTransformerBuilder();
                string result = transformer.TransformDecryptXslt(baseXslt, decryptedJson);

                txtOutputXslt.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Decryption XSLT Generation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        public class XsltTransformerBuilder
        {
            private XNamespace xsl = "http://www.w3.org/1999/XSL/Transform";

            private XDocument CreateBaseXsltDocument()
            {
                return new XDocument(
                    new XDeclaration("1.0", "UTF-8", null),
                    new XElement(xsl + "stylesheet",
                        new XAttribute("version", "3.0"),
                        new XAttribute(XNamespace.Xmlns + "xsl", xsl),
                        new XAttribute(XNamespace.Xmlns + "f", "http://www.composite.net/ns/function/1.0"),
                        new XAttribute(XNamespace.Xmlns + "in", "http://www.composite.net/ns/transformation/input/1.0"),
                        new XAttribute(XNamespace.Xmlns + "lang", "http://www.composite.net/ns/localization/1.0"),
                        new XAttribute(XNamespace.Xmlns + "msxsl", "urn:schemas-microsoft-com:xslt"),
                        new XAttribute(XNamespace.Xmlns + "user", "urn:XSLTExtension"),
                        new XAttribute("exclude-result-prefixes", "xsl in lang user f msxsl")
                    )
                );
            }

            private IEnumerable<XElement> BuildDynamicXsltElementsForJObject(JObject jsonObject, string jsonPathPrefix, XNamespace xsl, bool forEmptyStructure)
            {
                var elements = new List<XElement>();

                foreach (var property in jsonObject.Properties())
                {
                    string elementName = property.Name;
                    string currentItemJsonPath = string.IsNullOrEmpty(jsonPathPrefix) ? property.Name : $"{jsonPathPrefix}/{property.Name}";

                    if (property.Value is JObject nestedObject)
                    {
                        var element = new XElement(elementName);
                        element.Add(BuildDynamicXsltElementsForJObject(nestedObject, currentItemJsonPath, xsl, forEmptyStructure));
                        elements.Add(element);
                    }
                    else if (property.Value is JArray array)
                    {
                        var arrayContainerElement = new XElement(elementName);

                        if (!forEmptyStructure)
                        {
                            var forEachElement = new XElement(xsl + "for-each", new XAttribute("select", currentItemJsonPath));
                            if (array.Any() && array.First is JObject firstArrayItem)
                            {
                                forEachElement.Add(BuildDynamicXsltElementsForJObject(firstArrayItem, ".", xsl, forEmptyStructure));
                            }
                            arrayContainerElement.Add(forEachElement);
                        }
                        else
                        {
                            if (array.Any() && array.First is JObject firstArrayItem)
                            {
                                arrayContainerElement.Add(BuildDynamicXsltElementsForJObject(firstArrayItem, "", xsl, true));
                            }
                        }

                        elements.Add(arrayContainerElement);
                    }
                    else
                    {
                        var element = new XElement(elementName);
                        if (!forEmptyStructure)
                        {
                            element.Add(new XElement(xsl + "value-of", new XAttribute("select", currentItemJsonPath)));
                        }
                        elements.Add(element);
                    }
                }

                return elements;
            }
            public string TransformDecryptXslt(string baseXslt, string sampleJson)
            {
                if (string.IsNullOrWhiteSpace(baseXslt))
                    baseXslt = CreateBaseXsltDocument().ToString(SaveOptions.None);

                if (string.IsNullOrWhiteSpace(sampleJson))
                    throw new ArgumentException("Sample JSON is required.");

                var doc = XDocument.Parse(baseXslt);
                var stylesheet = doc.Root;

                var outputElement = stylesheet.Element(xsl + "output");
                if (outputElement == null)
                {
                    outputElement = new XElement(xsl + "output");
                    stylesheet.AddFirst(outputElement);
                }

                outputElement.SetAttributeValue("method", "xml");
                outputElement.SetAttributeValue("indent", "yes");
                outputElement.SetAttributeValue("omit-xml-declaration", "yes");

                var template = stylesheet.Descendants(xsl + "template")
                    .FirstOrDefault(t => t.Attribute("match")?.Value == "/Response");
                if (template == null)
                {
                    template = new XElement(xsl + "template", new XAttribute("match", "/Response"));
                    stylesheet.Add(template);
                }

                template.RemoveNodes();

                //JObject jsonRoot = JObject.Parse(sampleJson);
                JToken jsonRoot;
                if (sampleJson.TrimStart().StartsWith("["))
                {
                    var array = JArray.Parse(sampleJson);
                    jsonRoot = new JObject { ["root"] = array }; 
                }
                else
                {
                    jsonRoot = JObject.Parse(sampleJson);
                }

                var responseElement = new XElement(xsl + "element", new XAttribute("name", "Response"));

                var filledElements = BuildDataElements(jsonRoot, xsl, "$json", false);
                filledElements.Add(new XElement("errorCode"));
                filledElements.Add(new XElement("errorDescription"));

                var emptyElements = BuildDataElements(jsonRoot, xsl, "$json", true);
                emptyElements.Add(new XElement("errorCode", new XElement(xsl + "value-of", new XAttribute("select", "errorCode"))));
                emptyElements.Add(new XElement("errorDescription", new XElement(xsl + "value-of", new XAttribute("select", "errorDescription"))));

                var xsltStructure =
                    new XElement(xsl + "choose",
                        new XElement(xsl + "when", new XAttribute("test", "errorCode = ''"),
                            new XElement(xsl + "variable", new XAttribute("name", "encdata"), new XAttribute("select", "encdata")),
                            new XElement(xsl + "variable", new XAttribute("name", "json"), new XAttribute("select", "user:Decrypt_Go8cn_Out($encdata)")),
                            filledElements
                        ),
                        new XElement(xsl + "otherwise",
                            emptyElements
                        )
                    );

                responseElement.Add(xsltStructure);
                template.Add(responseElement);

                return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + doc.ToString(SaveOptions.None);
            }
            private List<XElement> BuildDataElements(JToken token, XNamespace xsl, string path = "$json", bool emptyOnly = false)
            {
                var elements = new List<XElement>();

                if (token is JObject obj)
                {
                    foreach (var prop in obj.Properties())
                    {
                        var fullPath = $"{path}/{prop.Name}";

                        if (prop.Value is JObject childObj)
                        {
                            var el = new XElement(prop.Name, BuildDataElements(childObj, xsl, fullPath, emptyOnly));
                            elements.Add(el);
                        }
                        else if (prop.Value is JArray array)
                        {
                            var container = new XElement(prop.Name);
                            if (!emptyOnly)
                            {
                                var forEach = new XElement(xsl + "for-each", new XAttribute("select", fullPath));
                                if (array.FirstOrDefault() is JObject itemObj)
                                    forEach.Add(BuildDataElements(itemObj, xsl, ".", emptyOnly));
                                container.Add(forEach);
                            }
                            else
                            {
                                if (array.FirstOrDefault() is JObject itemObj)
                                    container.Add(BuildDataElements(itemObj, xsl, "", emptyOnly));
                            }
                            elements.Add(container);
                        }
                        else
                        {
                            var el = new XElement(prop.Name);
                            if (!emptyOnly)
                                el.Add(new XElement(xsl + "value-of", new XAttribute("select", fullPath)));
                            elements.Add(el);
                        }
                    }
                }

                return elements;
            }


            //private List<XElement> BuildDataElements(JObject json, XNamespace xsl, bool emptyOnly)
            //{
            //    var list = new List<XElement>();

            //    foreach (var prop in json.Properties())
            //    {
            //        string key = prop.Name;

            //        var element = new XElement(key);

            //        if (!emptyOnly)
            //        {
            //            element.Add(new XElement(xsl + "value-of", new XAttribute("select", $"$json/{key}")));
            //        }

            //        list.Add(element);
            //    }

            //    return list;
            //}

            private IEnumerable<XElement> BuildDynamicXsltElementsForToken(JToken token, string jsonPath, bool forEmptyStructure)
            {
                var elements = new List<XElement>();

                if (token is JObject obj)
                {
                    foreach (var prop in obj.Properties())
                    {
                        string currentPath = jsonPath == "." ? prop.Name : $"{jsonPath}/{prop.Name}";

                        if (prop.Value is JArray arr)
                        {
                            var arrayElement = new XElement(prop.Name);

                            if (!forEmptyStructure)
                            {
                                var forEach = new XElement(xsl + "for-each", new XAttribute("select", currentPath));
                                if (arr.Any() && arr.First is JObject firstItem)
                                {
                                    forEach.Add(BuildDynamicXsltElementsForToken(firstItem, ".", forEmptyStructure));
                                }
                                arrayElement.Add(forEach);
                            }
                            else
                            {
                                if (arr.Any() && arr.First is JObject firstItem)
                                {
                                    arrayElement.Add(BuildDynamicXsltElementsForToken(firstItem, "", true));
                                }
                            }

                            elements.Add(arrayElement);
                        }
                        else if (prop.Value is JObject nestedObj)
                        {
                            var element = new XElement(prop.Name);
                            element.Add(BuildDynamicXsltElementsForToken(nestedObj, currentPath, forEmptyStructure));
                            elements.Add(element);
                        }
                        else
                        {
                            var element = new XElement(prop.Name);
                            if (!forEmptyStructure)
                            {
                                element.Add(new XElement(xsl + "value-of", new XAttribute("select", currentPath)));
                            }
                            elements.Add(element);
                        }
                    }
                }
                else if (token is JArray arr)
                {
                    if (!forEmptyStructure && arr.Any() && arr.First is JObject firstItem)
                    {
                        var forEach = new XElement(xsl + "for-each", new XAttribute("select", jsonPath));
                        forEach.Add(BuildDynamicXsltElementsForToken(firstItem, ".", forEmptyStructure));
                        elements.Add(forEach);
                    }
                }

                return elements;
            }

            private (string? path, JObject? firstItem) FindFirstArrayPath(JToken token, string currentPath = "$json")
            {
                if (token is JObject obj)
                {
                    foreach (var prop in obj.Properties())
                    {
                        var newPath = $"{currentPath}/{prop.Name}";
                        var (foundPath, foundItem) = FindFirstArrayPath(prop.Value, newPath);
                        if (foundPath != null)
                            return (foundPath, foundItem);
                    }
                }
                else if (token is JArray array && array.First is JObject first)
                {
                    return (currentPath, first);
                }

                return (null, null);
            }

            private string GetParentName(string path)
            {
                return path.Split('/').Last().Replace("$json", "").Trim('/');
            }

            public string TransformInputXslt(string inputXslt)
            {
                var doc = XDocument.Parse(inputXslt);
                var stylesheet = doc.Root;

                var outputElement = stylesheet.Element(xsl + "output");
                if (outputElement == null)
                {
                    outputElement = new XElement(xsl + "output");
                    stylesheet.AddFirst(outputElement);
                }

                outputElement.SetAttributeValue("method", "text");

                var template = stylesheet.Descendants(xsl + "template").FirstOrDefault(t => t.Attribute("match")?.Value == "/root");
                if (template == null)
                    throw new Exception("No <xsl:template match='/root'> found.");

                var variableNames = template.Elements(xsl + "variable")
                    .Where(v => v.Attribute("select") != null && !v.Attribute("select").Value.StartsWith("user:"))
                    .Select(v => v.Attribute("name")?.Value)
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .ToList();

                template.SetAttributeValue("match", "/");
                template.RemoveNodes();

                var inputJson = new XElement(xsl + "variable", new XAttribute("name", "InputJson"));
                inputJson.Add(new XElement(xsl + "text", "{"));

                for (int i = 0; i < variableNames.Count; i++)
                {
                    string name = variableNames[i];
                    inputJson.Add(new XElement(xsl + "text", $"\"{name}\":\""));
                    inputJson.Add(new XElement(xsl + "value-of", new XAttribute("select", $"{name}")));
                    inputJson.Add(new XElement(xsl + "text", "\""));
                    if (i < variableNames.Count - 1)
                    {
                        inputJson.Add(new XElement(xsl + "text", ","));
                    }
                }

                inputJson.Add(new XElement(xsl + "text", "}"));
                template.Add(inputJson);

                template.Add(
                    new XElement(xsl + "variable", new XAttribute("name", "encr"), new XAttribute("select", "user:Encrypt($InputJson)")),
                    new XElement(xsl + "text", "{"),
                    new XElement(xsl + "text", "\"encdata\":\""),
                    new XElement(xsl + "value-of", new XAttribute("select", "$encr")),
                    new XElement(xsl + "text", "\","),

                    new XElement(xsl + "text", "\"ReferenceNumber\":\"SBICR"),
                    new XElement(xsl + "value-of", new XAttribute("select", "user:GenerateNumber(20)")),
                    new XElement(xsl + "text", "\""),
                    new XElement(xsl + "text", "}")
                );

                return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + doc.ToString(SaveOptions.None);
            }
        }

        public class XRawCData : XText
        {
            public XRawCData(string text) : base(text) { }

            public override void WriteTo(System.Xml.XmlWriter writer)
            {
                writer.WriteCData(Value);
            }
        }
    }
}