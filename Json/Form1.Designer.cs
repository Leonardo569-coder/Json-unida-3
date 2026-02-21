namespace Json
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // UI controls
        private System.Windows.Forms.TextBox txtJson;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnPretty;
        private System.Windows.Forms.Button btnMinify;
        private System.Windows.Forms.Button btnValidate;
        private System.Windows.Forms.TextBox txtPath;
        private System.Windows.Forms.Label labelPath;
        private System.Windows.Forms.Button btnGetValue;
        private System.Windows.Forms.TextBox txtValue;
        private System.Windows.Forms.Label labelValue;
        private System.Windows.Forms.Button btnSetValue;
        private System.Windows.Forms.Button btnAddProperty;
        private System.Windows.Forms.Button btnRemoveProperty;
        private System.Windows.Forms.Button btnToClass;
        private System.Windows.Forms.Button btnFromClass;
        private System.Windows.Forms.Button btnMerge;
        private System.Windows.Forms.Button btnExtractKeys;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtJson = new TextBox();
            panelButtons = new Panel();
            btnOpen = new Button();
            btnSave = new Button();
            btnPretty = new Button();
            btnMinify = new Button();
            btnValidate = new Button();
            labelPath = new Label();
            txtPath = new TextBox();
            btnGetValue = new Button();
            labelValue = new Label();
            txtValue = new TextBox();
            btnSetValue = new Button();
            btnAddProperty = new Button();
            btnRemoveProperty = new Button();
            btnToClass = new Button();
            btnFromClass = new Button();
            btnMerge = new Button();
            btnExtractKeys = new Button();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // txtJson
            // 
            txtJson.AcceptsTab = true;
            txtJson.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtJson.Font = new Font("Consolas", 10F);
            txtJson.Location = new Point(12, 12);
            txtJson.Multiline = true;
            txtJson.Name = "txtJson";
            txtJson.ScrollBars = ScrollBars.Both;
            txtJson.Size = new Size(580, 590);
            txtJson.TabIndex = 0;
            txtJson.WordWrap = false;
            // 
            // panelButtons
            // 
            panelButtons.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panelButtons.Controls.Add(btnOpen);
            panelButtons.Controls.Add(btnSave);
            panelButtons.Controls.Add(btnPretty);
            panelButtons.Controls.Add(btnMinify);
            panelButtons.Controls.Add(btnValidate);
            panelButtons.Controls.Add(labelPath);
            panelButtons.Controls.Add(txtPath);
            panelButtons.Controls.Add(btnGetValue);
            panelButtons.Controls.Add(labelValue);
            panelButtons.Controls.Add(txtValue);
            panelButtons.Controls.Add(btnSetValue);
            panelButtons.Controls.Add(btnAddProperty);
            panelButtons.Controls.Add(btnRemoveProperty);
            panelButtons.Controls.Add(btnToClass);
            panelButtons.Controls.Add(btnFromClass);
            panelButtons.Controls.Add(btnMerge);
            panelButtons.Controls.Add(btnExtractKeys);
            panelButtons.Location = new Point(600, 12);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(208, 590);
            panelButtons.TabIndex = 1;
            // 
            // btnOpen
            // 
            btnOpen.Location = new Point(10, 10);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(188, 30);
            btnOpen.TabIndex = 0;
            btnOpen.Text = "Open...";
            btnOpen.Click += btnOpen_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(10, 46);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(188, 30);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save...";
            btnSave.Click += btnSave_Click;
            // 
            // btnPretty
            // 
            btnPretty.Location = new Point(10, 82);
            btnPretty.Name = "btnPretty";
            btnPretty.Size = new Size(188, 30);
            btnPretty.TabIndex = 2;
            btnPretty.Text = "Pretty Print";
            btnPretty.Click += btnPretty_Click;
            // 
            // btnMinify
            // 
            btnMinify.Location = new Point(10, 118);
            btnMinify.Name = "btnMinify";
            btnMinify.Size = new Size(188, 30);
            btnMinify.TabIndex = 3;
            btnMinify.Text = "Minify";
            btnMinify.Click += btnMinify_Click;
            // 
            // btnValidate
            // 
            btnValidate.Location = new Point(10, 154);
            btnValidate.Name = "btnValidate";
            btnValidate.Size = new Size(188, 30);
            btnValidate.TabIndex = 4;
            btnValidate.Text = "Validate";
            btnValidate.Click += btnValidate_Click;
            // 
            // labelPath
            // 
            labelPath.AutoSize = true;
            labelPath.Location = new Point(10, 190);
            labelPath.Name = "labelPath";
            labelPath.Size = new Size(77, 20);
            labelPath.TabIndex = 5;
            labelPath.Text = "Path (dot):";
            // 
            // txtPath
            // 
            txtPath.Location = new Point(10, 210);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(188, 27);
            txtPath.TabIndex = 6;
            // 
            // btnGetValue
            // 
            btnGetValue.Location = new Point(10, 246);
            btnGetValue.Name = "btnGetValue";
            btnGetValue.Size = new Size(188, 30);
            btnGetValue.TabIndex = 7;
            btnGetValue.Text = "Get Value";
            btnGetValue.Click += btnGetValue_Click;
            // 
            // labelValue
            // 
            labelValue.AutoSize = true;
            labelValue.Location = new Point(10, 282);
            labelValue.Name = "labelValue";
            labelValue.Size = new Size(48, 20);
            labelValue.TabIndex = 8;
            labelValue.Text = "Value:";
            // 
            // txtValue
            // 
            txtValue.Location = new Point(10, 300);
            txtValue.Name = "txtValue";
            txtValue.Size = new Size(188, 27);
            txtValue.TabIndex = 9;
            // 
            // btnSetValue
            // 
            btnSetValue.Location = new Point(10, 336);
            btnSetValue.Name = "btnSetValue";
            btnSetValue.Size = new Size(188, 30);
            btnSetValue.TabIndex = 10;
            btnSetValue.Text = "Set Value";
            btnSetValue.Click += btnSetValue_Click;
            // 
            // btnAddProperty
            // 
            btnAddProperty.Location = new Point(10, 372);
            btnAddProperty.Name = "btnAddProperty";
            btnAddProperty.Size = new Size(188, 30);
            btnAddProperty.TabIndex = 11;
            btnAddProperty.Text = "Add Property";
            btnAddProperty.Click += btnAddProperty_Click;
            // 
            // btnRemoveProperty
            // 
            btnRemoveProperty.Location = new Point(10, 408);
            btnRemoveProperty.Name = "btnRemoveProperty";
            btnRemoveProperty.Size = new Size(188, 30);
            btnRemoveProperty.TabIndex = 12;
            btnRemoveProperty.Text = "Remove";
            btnRemoveProperty.Click += btnRemoveProperty_Click;
            // 
            // btnToClass
            // 
            btnToClass.Location = new Point(10, 444);
            btnToClass.Name = "btnToClass";
            btnToClass.Size = new Size(188, 30);
            btnToClass.TabIndex = 13;
            btnToClass.Text = "Deserialize to Example";
            btnToClass.Click += btnToClass_Click;
            // 
            // btnFromClass
            // 
            btnFromClass.Location = new Point(10, 480);
            btnFromClass.Name = "btnFromClass";
            btnFromClass.Size = new Size(188, 30);
            btnFromClass.TabIndex = 14;
            btnFromClass.Text = "Serialize Example";
            btnFromClass.Click += btnFromClass_Click;
            // 
            // btnMerge
            // 
            btnMerge.Location = new Point(10, 516);
            btnMerge.Name = "btnMerge";
            btnMerge.Size = new Size(188, 30);
            btnMerge.TabIndex = 15;
            btnMerge.Text = "Merge with...";
            btnMerge.Click += btnMerge_Click;
            // 
            // btnExtractKeys
            // 
            btnExtractKeys.Location = new Point(10, 552);
            btnExtractKeys.Name = "btnExtractKeys";
            btnExtractKeys.Size = new Size(188, 30);
            btnExtractKeys.TabIndex = 16;
            btnExtractKeys.Text = "Extract Keys";
            btnExtractKeys.Click += btnExtractKeys_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.Filter = "JSON files|*.json|All files|*.*";
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.Filter = "JSON files|*.json|All files|*.*";
            // 
            // Form1
            // 
            ClientSize = new Size(820, 614);
            Controls.Add(txtJson);
            Controls.Add(panelButtons);
            Name = "Form1";
            Text = "JSON Processor";
            Load += Form1_Load;
            panelButtons.ResumeLayout(false);
            panelButtons.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
