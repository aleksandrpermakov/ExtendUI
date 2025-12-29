namespace ExtendUI
{
    partial class AddUIForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.rbUserInput = new System.Windows.Forms.RadioButton();
            this.rbAddFile = new System.Windows.Forms.RadioButton();
            this.btnCreate = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tbNameItem = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // rbUserInput
            // 
            this.rbUserInput.AutoSize = true;
            this.rbUserInput.Checked = true;
            this.rbUserInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rbUserInput.Location = new System.Drawing.Point(18, 3);
            this.rbUserInput.Name = "rbUserInput";
            this.rbUserInput.Size = new System.Drawing.Size(138, 28);
            this.rbUserInput.TabIndex = 0;
            this.rbUserInput.TabStop = true;
            this.rbUserInput.Text = "Польз. ввод";
            this.rbUserInput.UseVisualStyleBackColor = true;
            // 
            // rbAddFile
            // 
            this.rbAddFile.AutoSize = true;
            this.rbAddFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rbAddFile.Location = new System.Drawing.Point(18, 30);
            this.rbAddFile.Name = "rbAddFile";
            this.rbAddFile.Size = new System.Drawing.Size(187, 28);
            this.rbAddFile.TabIndex = 0;
            this.rbAddFile.Text = "Прикрепить файл";
            this.rbAddFile.UseVisualStyleBackColor = true;
            // 
            // btnCreate
            // 
            this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCreate.Location = new System.Drawing.Point(365, 12);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(100, 57);
            this.btnCreate.TabIndex = 1;
            this.btnCreate.Text = "Создать";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.rbUserInput);
            this.panel1.Controls.Add(this.rbAddFile);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(224, 61);
            this.panel1.TabIndex = 2;
            // 
            // tbNameItem
            // 
            this.tbNameItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbNameItem.Location = new System.Drawing.Point(252, 12);
            this.tbNameItem.Multiline = true;
            this.tbNameItem.Name = "tbNameItem";
            this.tbNameItem.Size = new System.Drawing.Size(107, 57);
            this.tbNameItem.TabIndex = 3;
            this.tbNameItem.Text = "Назовите элемент";
            // 
            // AddUIForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(477, 103);
            this.Controls.Add(this.tbNameItem);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnCreate);
            this.Name = "AddUIForm";
            this.Text = "AddUIForm";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton rbUserInput;
        private System.Windows.Forms.RadioButton rbAddFile;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox tbNameItem;
    }
}