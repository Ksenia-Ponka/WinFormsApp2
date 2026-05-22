namespace WinFormsApp2
{
    partial class frmBlinds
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
            txtWidth = new TextBox();
            txtHeight = new TextBox();
            rbtAluminium = new RadioButton();
            rbtPlastic = new RadioButton();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblResult = new Label();
            btnCalc = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // txtWidth
            // 
            txtWidth.Location = new Point(133, 17);
            txtWidth.Name = "txtWidth";
            txtWidth.Size = new Size(125, 27);
            txtWidth.TabIndex = 0;
            // 
            // txtHeight
            // 
            txtHeight.Location = new Point(133, 65);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(125, 27);
            txtHeight.TabIndex = 1;
            // 
            // rbtAluminium
            // 
            rbtAluminium.AutoSize = true;
            rbtAluminium.Location = new Point(25, 120);
            rbtAluminium.Name = "rbtAluminium";
            rbtAluminium.Size = new Size(97, 24);
            rbtAluminium.TabIndex = 2;
            rbtAluminium.TabStop = true;
            rbtAluminium.Text = "Алюміній";
            rbtAluminium.UseVisualStyleBackColor = true;
            // 
            // rbtPlastic
            // 
            rbtPlastic.AutoSize = true;
            rbtPlastic.Location = new Point(162, 120);
            rbtPlastic.Name = "rbtPlastic";
            rbtPlastic.Size = new Size(86, 24);
            rbtPlastic.TabIndex = 3;
            rbtPlastic.TabStop = true;
            rbtPlastic.Text = "Пластик";
            rbtPlastic.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 20);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 4;
            label1.Text = "Ширина";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 68);
            label2.Name = "label2";
            label2.Size = new Size(57, 20);
            label2.TabIndex = 5;
            label2.Text = "Висота";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(264, 24);
            label3.Name = "label3";
            label3.Size = new Size(27, 20);
            label3.TabIndex = 6;
            label3.Text = "см";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(264, 72);
            label4.Name = "label4";
            label4.Size = new Size(27, 20);
            label4.TabIndex = 7;
            label4.Text = "см";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(26, 167);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(66, 20);
            lblResult.TabIndex = 8;
            lblResult.Text = "Вартість";
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(25, 209);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(116, 29);
            btnCalc.TabIndex = 9;
            btnCalc.Text = "Розрахунок";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(178, 209);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(94, 29);
            btnExit.TabIndex = 10;
            btnExit.Text = "Вихід";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // frmBlinds
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(307, 260);
            Controls.Add(btnExit);
            Controls.Add(btnCalc);
            Controls.Add(lblResult);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(rbtPlastic);
            Controls.Add(rbtAluminium);
            Controls.Add(txtHeight);
            Controls.Add(txtWidth);
            Name = "frmBlinds";
            Text = "Жалюзі";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtWidth;
        private TextBox txtHeight;
        private RadioButton rbtAluminium;
        private RadioButton rbtPlastic;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblResult;
        private Button btnCalc;
        private Button btnExit;
    }
}
