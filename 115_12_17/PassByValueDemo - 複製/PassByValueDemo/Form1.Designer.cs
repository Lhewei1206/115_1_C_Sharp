namespace PassByValueDemo
{
    partial class Form1
    {
        private System.Windows.Forms.Label originalValueLabel;
        private System.Windows.Forms.TextBox originalValueTextBox;
        private System.Windows.Forms.Label modifiedValueLabel;
        private System.Windows.Forms.Label modifiedValueOutputLabel;
        private System.Windows.Forms.Label processingValueLabel;
        private System.Windows.Forms.Label processingValueOutputLabel;
        private System.Windows.Forms.Button startButton;

        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.originalValueLabel = new System.Windows.Forms.Label();
            this.originalValueTextBox = new System.Windows.Forms.TextBox();
            this.modifiedValueLabel = new System.Windows.Forms.Label();
            this.modifiedValueOutputLabel = new System.Windows.Forms.Label();
            this.processingValueLabel = new System.Windows.Forms.Label();
            this.processingValueOutputLabel = new System.Windows.Forms.Label();
            this.startButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // originalValueLabel
            // 
            this.originalValueLabel.AutoSize = true;
            this.originalValueLabel.Location = new System.Drawing.Point(45, 50);
            this.originalValueLabel.Name = "originalValueLabel";
            this.originalValueLabel.Size = new System.Drawing.Size(200, 45);
            this.originalValueLabel.TabIndex = 0;
            this.originalValueLabel.Text = "原本的值：";
            // 
            // originalValueTextBox
            // 
            this.originalValueTextBox.Location = new System.Drawing.Point(245, 47);
            this.originalValueTextBox.Name = "originalValueTextBox";
            this.originalValueTextBox.Size = new System.Drawing.Size(470, 55);
            this.originalValueTextBox.TabIndex = 1;
            // 
            // modifiedValueLabel
            // 
            this.modifiedValueLabel.AutoSize = true;
            this.modifiedValueLabel.Location = new System.Drawing.Point(45, 200);
            this.modifiedValueLabel.Name = "modifiedValueLabel";
            this.modifiedValueLabel.Size = new System.Drawing.Size(272, 45);
            this.modifiedValueLabel.TabIndex = 2;
            this.modifiedValueLabel.Text = "修改過後的值：";
            // 
            // modifiedValueOutputLabel
            // 
            this.modifiedValueOutputLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.modifiedValueOutputLabel.Location = new System.Drawing.Point(305, 196);
            this.modifiedValueOutputLabel.Name = "modifiedValueOutputLabel";
            this.modifiedValueOutputLabel.Size = new System.Drawing.Size(410, 49);
            this.modifiedValueOutputLabel.TabIndex = 3;
            this.modifiedValueOutputLabel.Text = "-";
            this.modifiedValueOutputLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // processingValueLabel
            // 
            this.processingValueLabel.AutoSize = true;
            this.processingValueLabel.Location = new System.Drawing.Point(45, 125);
            this.processingValueLabel.Name = "processingValueLabel";
            this.processingValueLabel.Size = new System.Drawing.Size(200, 45);
            this.processingValueLabel.TabIndex = 4;
            this.processingValueLabel.Text = "修改中的值";
            // 
            // processingValueOutputLabel
            // 
            this.processingValueOutputLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.processingValueOutputLabel.Location = new System.Drawing.Point(305, 125);
            this.processingValueOutputLabel.Name = "processingValueOutputLabel";
            this.processingValueOutputLabel.Size = new System.Drawing.Size(410, 49);
            this.processingValueOutputLabel.TabIndex = 5;
            this.processingValueOutputLabel.Text = "-";
            this.processingValueOutputLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // startButton
            // 
            this.startButton.Location = new System.Drawing.Point(305, 285);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(150, 55);
            this.startButton.TabIndex = 6;
            this.startButton.Text = "開始";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(21F, 45F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(848, 410);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.processingValueOutputLabel);
            this.Controls.Add(this.processingValueLabel);
            this.Controls.Add(this.modifiedValueOutputLabel);
            this.Controls.Add(this.modifiedValueLabel);
            this.Controls.Add(this.originalValueTextBox);
            this.Controls.Add(this.originalValueLabel);
            this.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "傳值示範";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}

