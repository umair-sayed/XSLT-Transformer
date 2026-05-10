namespace XsltTransformerTool
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtInputXslt = new TextBox();
            txtOutputXslt = new TextBox();
            btnTransform = new Button();
            btnDecrypt = new Button();
            txtDataSourceId = new TextBox();
            labelInput = new Label();
            labelOutput = new Label();
            labelDataSourceId = new Label();
            labelInputType = new Label();
            rbXml = new RadioButton();
            rbJson = new RadioButton();
            labelContentToProcess = new Label();
            SuspendLayout();
            txtInputXslt.BackColor = Color.WhiteSmoke;
            txtInputXslt.BorderStyle = BorderStyle.FixedSingle;
            txtInputXslt.Font = new Font("Consolas", 10F);
            txtInputXslt.ForeColor = Color.DarkSlateGray;
            txtInputXslt.Location = new Point(22, 46);
            txtInputXslt.Multiline = true;
            txtInputXslt.Name = "txtInputXslt";
            txtInputXslt.ScrollBars = ScrollBars.Both;
            txtInputXslt.Size = new Size(337, 287);
            txtInputXslt.TabIndex = 7;
            txtOutputXslt.BackColor = Color.WhiteSmoke;
            txtOutputXslt.BorderStyle = BorderStyle.FixedSingle;
            txtOutputXslt.Font = new Font("Consolas", 10F);
            txtOutputXslt.ForeColor = Color.DarkSlateGray;
            txtOutputXslt.Location = new Point(540, 46);
            txtOutputXslt.Multiline = true;
            txtOutputXslt.Name = "txtOutputXslt";
            txtOutputXslt.ScrollBars = ScrollBars.Both;
            txtOutputXslt.Size = new Size(337, 287);
            txtOutputXslt.TabIndex = 8;
            btnTransform.BackColor = Color.MediumSlateBlue;
            btnTransform.FlatStyle = FlatStyle.Flat;
            btnTransform.ForeColor = Color.White;
            btnTransform.Location = new Point(388, 115);
            btnTransform.Name = "btnTransform";
            btnTransform.Size = new Size(124, 46);
            btnTransform.TabIndex = 11;
            btnTransform.Text = "Input XSLT";
            btnTransform.UseVisualStyleBackColor = false;
            btnTransform.Click += btnTransform_Click;
            btnDecrypt.BackColor = Color.SeaGreen;
            btnDecrypt.FlatStyle = FlatStyle.Flat;
            btnDecrypt.ForeColor = Color.White;
            btnDecrypt.Location = new Point(388, 184);
            btnDecrypt.Name = "btnDecrypt";
            btnDecrypt.Size = new Size(124, 46);
            btnDecrypt.TabIndex = 12;
            btnDecrypt.Text = "Output XSLT";
            btnDecrypt.UseVisualStyleBackColor = false;
            btnDecrypt.Click += btnDecrypt_ClickAsync;
            txtDataSourceId.BackColor = Color.Honeydew;
            txtDataSourceId.BorderStyle = BorderStyle.FixedSingle;
            txtDataSourceId.Font = new Font("Consolas", 10F);
            txtDataSourceId.ForeColor = Color.DarkGreen;
            txtDataSourceId.Location = new Point(146, 353);
            txtDataSourceId.Name = "txtDataSourceId";
            txtDataSourceId.Size = new Size(112, 27);
            txtDataSourceId.TabIndex = 9;
            labelInput.AutoSize = true;
            labelInput.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelInput.Location = new Point(22, 17);
            labelInput.Name = "labelInput";
            labelInput.Size = new Size(85, 20);
            labelInput.TabIndex = 0;
            labelInput.Text = "Old XSLT";
            labelOutput.AutoSize = true;
            labelOutput.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelOutput.Location = new Point(540, 17);
            labelOutput.Name = "labelOutput";
            labelOutput.Size = new Size(97, 20);
            labelOutput.TabIndex = 1;
            labelOutput.Text = "New XSLT";
            labelDataSourceId.AutoSize = true;
            labelDataSourceId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelDataSourceId.Location = new Point(22, 356);
            labelDataSourceId.Name = "labelDataSourceId";
            labelDataSourceId.Size = new Size(113, 20);
            labelDataSourceId.TabIndex = 2;
            labelDataSourceId.Text = "DataSource ID:";
            labelInputType.AutoSize = true;
            labelInputType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelInputType.Location = new Point(22, 397);
            labelInputType.Name = "labelInputType";
            labelInputType.Size = new Size(144, 20);
            labelInputType.TabIndex = 3;
            labelInputType.Text = "Return Type:";
            rbXml.AutoSize = true;
            rbXml.Checked = true;
            rbXml.Font = new Font("Segoe UI", 9F);
            rbXml.Location = new Point(180, 397);
            rbXml.Name = "rbXml";
            rbXml.Size = new Size(59, 24);
            rbXml.TabIndex = 4;
            rbXml.TabStop = true;
            rbXml.Text = "XML";
            rbJson.AutoSize = true;
            rbJson.Font = new Font("Segoe UI", 9F);
            rbJson.Location = new Point(259, 397);
            rbJson.Name = "rbJson";
            rbJson.Size = new Size(65, 24);
            rbJson.TabIndex = 5;
            rbJson.Text = "JSON";
            labelContentToProcess.AutoSize = true;
            labelContentToProcess.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelContentToProcess.Location = new Point(22, 437);
            labelContentToProcess.Name = "labelContentToProcess";
            labelContentToProcess.Size = new Size(304, 20);
            labelContentToProcess.TabIndex = 6;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 248, 255);
            ClientSize = new Size(900, 500);
            Controls.Add(labelInput);
            Controls.Add(labelOutput);
            Controls.Add(labelDataSourceId);
            Controls.Add(labelInputType);
            Controls.Add(rbXml);
            Controls.Add(rbJson);
            Controls.Add(labelContentToProcess);
            Controls.Add(txtInputXslt);
            Controls.Add(txtOutputXslt);
            Controls.Add(txtDataSourceId);
            Controls.Add(btnTransform);
            Controls.Add(btnDecrypt);
            Font = new Font("Segoe UI", 10F);
            Name = "Form1";
            Text = "XSLT Transformation & Decryption Tool";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelInput;
        private Label labelOutput;
        private Label labelDataSourceId;
        private Label labelInputType;
        private RadioButton rbXml;
        private RadioButton rbJson;
        private Label labelContentToProcess;

        private TextBox txtInputXslt;
        private TextBox txtOutputXslt;
        private Button btnTransform;
        private Button btnDecrypt;
        private TextBox txtDataSourceId;
    }
}
#endregion