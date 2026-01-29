
namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        private void InitializeComponent()
        {
            this.txtSize = new System.Windows.Forms.TextBox();
            this.txtMin = new System.Windows.Forms.TextBox();
            this.txtMax = new System.Windows.Forms.TextBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnSort = new System.Windows.Forms.Button();
            this.lbSource = new System.Windows.Forms.ListBox();
            this.lbBubble = new System.Windows.Forms.ListBox();
            this.lbInsertion = new System.Windows.Forms.ListBox();
            this.lbQuick = new System.Windows.Forms.ListBox();
            this.lblBubbleStatus = new System.Windows.Forms.Label();
            this.lblInsertionStatus = new System.Windows.Forms.Label();
            this.lblQuickStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtSize
            // 
            this.txtSize.Location = new System.Drawing.Point(12, 24);
            this.txtSize.Name = "txtSize";
            this.txtSize.Size = new System.Drawing.Size(231, 20);
            this.txtSize.TabIndex = 0;
            this.txtSize.Text = "Размер массива";
            // 
            // txtMin
            // 
            this.txtMin.Location = new System.Drawing.Point(12, 77);
            this.txtMin.Name = "txtMin";
            this.txtMin.Size = new System.Drawing.Size(231, 20);
            this.txtMin.TabIndex = 1;
            this.txtMin.Text = "Min";
            // 
            // txtMax
            // 
            this.txtMax.Location = new System.Drawing.Point(12, 139);
            this.txtMax.Name = "txtMax";
            this.txtMax.Size = new System.Drawing.Size(231, 20);
            this.txtMax.TabIndex = 2;
            this.txtMax.Text = "Max";
            // 
            // btnGenerate
            // 
            this.btnGenerate.Location = new System.Drawing.Point(337, 24);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(120, 23);
            this.btnGenerate.TabIndex = 3;
            this.btnGenerate.Text = "Сгенерировать";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // btnSort
            // 
            this.btnSort.Location = new System.Drawing.Point(337, 135);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(120, 23);
            this.btnSort.TabIndex = 4;
            this.btnSort.Text = "Сортировать ";
            this.btnSort.UseVisualStyleBackColor = true;
            this.btnSort.Click += new System.EventHandler(this.btnSort_Click);
            // 
            // lbSource
            // 
            this.lbSource.FormattingEnabled = true;
            this.lbSource.Location = new System.Drawing.Point(12, 247);
            this.lbSource.Name = "lbSource";
            this.lbSource.Size = new System.Drawing.Size(172, 199);
            this.lbSource.TabIndex = 5;
            // 
            // lbBubble
            // 
            this.lbBubble.FormattingEnabled = true;
            this.lbBubble.Location = new System.Drawing.Point(245, 247);
            this.lbBubble.Name = "lbBubble";
            this.lbBubble.Size = new System.Drawing.Size(153, 199);
            this.lbBubble.TabIndex = 6;
            // 
            // lbInsertion
            // 
            this.lbInsertion.FormattingEnabled = true;
            this.lbInsertion.Location = new System.Drawing.Point(453, 247);
            this.lbInsertion.Name = "lbInsertion";
            this.lbInsertion.Size = new System.Drawing.Size(154, 199);
            this.lbInsertion.TabIndex = 7;
            // 
            // lbQuick
            // 
            this.lbQuick.FormattingEnabled = true;
            this.lbQuick.Location = new System.Drawing.Point(640, 247);
            this.lbQuick.Name = "lbQuick";
            this.lbQuick.Size = new System.Drawing.Size(148, 199);
            this.lbQuick.TabIndex = 8;
            // 
            // lblBubbleStatus
            // 
            this.lblBubbleStatus.AutoSize = true;
            this.lblBubbleStatus.Location = new System.Drawing.Point(501, 53);
            this.lblBubbleStatus.Name = "lblBubbleStatus";
            this.lblBubbleStatus.Size = new System.Drawing.Size(35, 13);
            this.lblBubbleStatus.TabIndex = 9;
            this.lblBubbleStatus.Text = "label1";
            // 
            // lblInsertionStatus
            // 
            this.lblInsertionStatus.AutoSize = true;
            this.lblInsertionStatus.Location = new System.Drawing.Point(501, 102);
            this.lblInsertionStatus.Name = "lblInsertionStatus";
            this.lblInsertionStatus.Size = new System.Drawing.Size(35, 13);
            this.lblInsertionStatus.TabIndex = 10;
            this.lblInsertionStatus.Text = "label2";
            // 
            // lblQuickStatus
            // 
            this.lblQuickStatus.AutoSize = true;
            this.lblQuickStatus.Location = new System.Drawing.Point(501, 145);
            this.lblQuickStatus.Name = "lblQuickStatus";
            this.lblQuickStatus.Size = new System.Drawing.Size(35, 13);
            this.lblQuickStatus.TabIndex = 11;
            this.lblQuickStatus.Text = "label3";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblQuickStatus);
            this.Controls.Add(this.lblInsertionStatus);
            this.Controls.Add(this.lblBubbleStatus);
            this.Controls.Add(this.lbQuick);
            this.Controls.Add(this.lbInsertion);
            this.Controls.Add(this.lbBubble);
            this.Controls.Add(this.lbSource);
            this.Controls.Add(this.btnSort);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.txtMax);
            this.Controls.Add(this.txtMin);
            this.Controls.Add(this.txtSize);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtSize;
        private System.Windows.Forms.TextBox txtMin;
        private System.Windows.Forms.TextBox txtMax;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.ListBox lbSource;
        private System.Windows.Forms.ListBox lbBubble;
        private System.Windows.Forms.ListBox lbInsertion;
        private System.Windows.Forms.ListBox lbQuick;
        private System.Windows.Forms.Label lblBubbleStatus;
        private System.Windows.Forms.Label lblInsertionStatus;
        private System.Windows.Forms.Label lblQuickStatus;
    }
}

