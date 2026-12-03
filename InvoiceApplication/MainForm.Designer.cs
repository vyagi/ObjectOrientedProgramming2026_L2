namespace InvoiceApplication
{
    partial class MainForm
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
            pathTextBox = new TextBox();
            openButton = new Button();
            resultTextBox = new TextBox();
            categoryButton = new Button();
            SuspendLayout();
            // 
            // pathTextBox
            // 
            pathTextBox.Location = new Point(12, 10);
            pathTextBox.Name = "pathTextBox";
            pathTextBox.Size = new Size(776, 23);
            pathTextBox.TabIndex = 0;
            pathTextBox.Text = "Invoices.txt";
            // 
            // openButton
            // 
            openButton.Location = new Point(12, 43);
            openButton.Name = "openButton";
            openButton.Size = new Size(75, 23);
            openButton.TabIndex = 1;
            openButton.Text = "Open";
            openButton.UseVisualStyleBackColor = true;
            openButton.Click += openButton_Click;
            // 
            // resultTextBox
            // 
            resultTextBox.Location = new Point(9, 72);
            resultTextBox.Multiline = true;
            resultTextBox.Name = "resultTextBox";
            resultTextBox.Size = new Size(779, 366);
            resultTextBox.TabIndex = 2;
            // 
            // categoryButton
            // 
            categoryButton.Location = new Point(97, 44);
            categoryButton.Name = "categoryButton";
            categoryButton.Size = new Size(75, 23);
            categoryButton.TabIndex = 3;
            categoryButton.Text = "Categories";
            categoryButton.UseVisualStyleBackColor = true;
            categoryButton.Click += categoryButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(categoryButton);
            Controls.Add(resultTextBox);
            Controls.Add(openButton);
            Controls.Add(pathTextBox);
            Name = "MainForm";
            Text = "Invoice Manager";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox pathTextBox;
        private Button openButton;
        private TextBox resultTextBox;
        private Button categoryButton;
    }
}
