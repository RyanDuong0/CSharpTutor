namespace CSharpTutor
{
    partial class Dashboard
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            CodeEditor = new TextBox();
            btnRun = new Button();
            txtOutput = new TextBox();
            SuspendLayout();
            // 
            // CodeEditor
            // 
            CodeEditor.Dock = DockStyle.Top;
            CodeEditor.Font = new Font("Consolas", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CodeEditor.Location = new Point(0, 0);
            CodeEditor.Multiline = true;
            CodeEditor.Name = "CodeEditor";
            CodeEditor.ScrollBars = ScrollBars.Both;
            CodeEditor.Size = new Size(1552, 398);
            CodeEditor.TabIndex = 0;
            CodeEditor.TextChanged += CodeEditor_TextChanged;
            // 
            // btnRun
            // 
            btnRun.Font = new Font("Consolas", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRun.Location = new Point(1405, 352);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(112, 34);
            btnRun.TabIndex = 1;
            btnRun.Text = "Run";
            btnRun.UseVisualStyleBackColor = true;
            btnRun.Click += btnRun_Click;
            // 
            // txtOutput
            // 
            txtOutput.Dock = DockStyle.Fill;
            txtOutput.Font = new Font("Consolas", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOutput.Location = new Point(0, 398);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Size = new Size(1552, 408);
            txtOutput.TabIndex = 2;
            txtOutput.TextChanged += txtOutput_TextChanged_1;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1552, 806);
            Controls.Add(txtOutput);
            Controls.Add(btnRun);
            Controls.Add(CodeEditor);
            Name = "Dashboard";
            Text = ":w";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox CodeEditor;
        private Button btnRun;
        private TextBox txtOutput;
    }
}
