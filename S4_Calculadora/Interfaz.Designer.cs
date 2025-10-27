namespace S4_Calculadora
{
    partial class Interfaz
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
            label1 = new Label();
            txBox_Result = new TextBox();
            panel1 = new Panel();
            panel2 = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            btn_Result = new Button();
            btn_Limp = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            btn_Mult = new Button();
            btn_Div = new Button();
            btn0 = new Button();
            btn_Punto = new Button();
            btn_Menos = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            btn_Mas = new Button();
            btn6 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btn_Elim = new Button();
            btn9 = new Button();
            btn8 = new Button();
            btn7 = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Poppins", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(28, 25);
            label1.Name = "label1";
            label1.Size = new Size(126, 31);
            label1.TabIndex = 0;
            label1.Text = "Calculadora";
          //  label1.Click += label1_Click;
            // 
            // txBox_Result
            // 
            txBox_Result.Font = new Font("Poppins Medium", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txBox_Result.Location = new Point(6, 17);
            txBox_Result.Multiline = true;
            txBox_Result.Name = "txBox_Result";
            txBox_Result.Size = new Size(538, 102);
            txBox_Result.TabIndex = 1;
            txBox_Result.Text = "3432";
            txBox_Result.TextAlign = HorizontalAlignment.Right;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(24, 32, 51);
            panel1.Controls.Add(txBox_Result);
            panel1.Location = new Point(28, 65);
            panel1.Name = "panel1";
            panel1.Size = new Size(550, 134);
            panel1.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(24, 32, 51);
            panel2.Controls.Add(tableLayoutPanel2);
            panel2.Controls.Add(tableLayoutPanel1);
            panel2.Location = new Point(28, 205);
            panel2.Name = "panel2";
            panel2.Size = new Size(550, 604);
            panel2.TabIndex = 3;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(btn_Result, 1, 0);
            tableLayoutPanel2.Controls.Add(btn_Limp, 0, 0);
            tableLayoutPanel2.Location = new Point(3, 465);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(544, 136);
            tableLayoutPanel2.TabIndex = 5;
            // 
            // btn_Result
            // 
            btn_Result.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn_Result.BackColor = Color.FromArgb(209, 63, 50);
            btn_Result.Font = new Font("Poppins", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_Result.ForeColor = Color.White;
            btn_Result.Location = new Point(275, 3);
            btn_Result.Name = "btn_Result";
            btn_Result.Size = new Size(266, 130);
            btn_Result.TabIndex = 19;
            btn_Result.Text = "=";
            btn_Result.UseVisualStyleBackColor = false;
            // 
            // btn_Limp
            // 
            btn_Limp.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn_Limp.BackColor = Color.FromArgb(59, 70, 99);
            btn_Limp.Font = new Font("Poppins", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_Limp.ForeColor = Color.White;
            btn_Limp.Location = new Point(3, 3);
            btn_Limp.Name = "btn_Limp";
            btn_Limp.Size = new Size(266, 130);
            btn_Limp.TabIndex = 18;
            btn_Limp.Text = "Limpiar";
            btn_Limp.UseVisualStyleBackColor = false;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btn_Mult, 3, 3);
            tableLayoutPanel1.Controls.Add(btn_Div, 2, 3);
            tableLayoutPanel1.Controls.Add(btn0, 1, 3);
            tableLayoutPanel1.Controls.Add(btn_Punto, 0, 3);
            tableLayoutPanel1.Controls.Add(btn_Menos, 3, 2);
            tableLayoutPanel1.Controls.Add(btn3, 2, 2);
            tableLayoutPanel1.Controls.Add(btn2, 1, 2);
            tableLayoutPanel1.Controls.Add(btn1, 0, 2);
            tableLayoutPanel1.Controls.Add(btn_Mas, 3, 1);
            tableLayoutPanel1.Controls.Add(btn6, 2, 1);
            tableLayoutPanel1.Controls.Add(btn5, 1, 1);
            tableLayoutPanel1.Controls.Add(btn4, 0, 1);
            tableLayoutPanel1.Controls.Add(btn_Elim, 3, 0);
            tableLayoutPanel1.Controls.Add(btn9, 2, 0);
            tableLayoutPanel1.Controls.Add(btn8, 1, 0);
            tableLayoutPanel1.Controls.Add(btn7, 0, 0);
            tableLayoutPanel1.Location = new Point(3, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(544, 445);
            tableLayoutPanel1.TabIndex = 4;
          //  tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // btn_Mult
            // 
            btn_Mult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn_Mult.Font = new Font("Poppins", 14F, FontStyle.Bold);
            btn_Mult.Location = new Point(411, 336);
            btn_Mult.Name = "btn_Mult";
            btn_Mult.Size = new Size(130, 106);
            btn_Mult.TabIndex = 19;
            btn_Mult.Text = "*";
            btn_Mult.UseVisualStyleBackColor = true;
            // 
            // btn_Div
            // 
            btn_Div.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn_Div.Font = new Font("Poppins", 14F, FontStyle.Bold);
            btn_Div.Location = new Point(275, 336);
            btn_Div.Name = "btn_Div";
            btn_Div.Size = new Size(130, 106);
            btn_Div.TabIndex = 18;
            btn_Div.Text = "/";
            btn_Div.UseVisualStyleBackColor = true;
            // 
            // btn0
            // 
            btn0.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn0.Font = new Font("Poppins", 14F, FontStyle.Bold);
            btn0.Location = new Point(139, 336);
            btn0.Name = "btn0";
            btn0.Size = new Size(130, 106);
            btn0.TabIndex = 17;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            // 
            // btn_Punto
            // 
            btn_Punto.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn_Punto.Font = new Font("Poppins", 14F, FontStyle.Bold);
            btn_Punto.Location = new Point(3, 336);
            btn_Punto.Name = "btn_Punto";
            btn_Punto.Size = new Size(130, 106);
            btn_Punto.TabIndex = 16;
            btn_Punto.Text = ".";
            btn_Punto.UseVisualStyleBackColor = true;
            // 
            // btn_Menos
            // 
            btn_Menos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn_Menos.Font = new Font("Poppins", 14F, FontStyle.Bold);
            btn_Menos.Location = new Point(411, 225);
            btn_Menos.Name = "btn_Menos";
            btn_Menos.Size = new Size(130, 105);
            btn_Menos.TabIndex = 15;
            btn_Menos.Text = "-";
            btn_Menos.UseVisualStyleBackColor = true;
            // 
            // btn3
            // 
            btn3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn3.Font = new Font("Poppins", 14F, FontStyle.Bold);
            btn3.Location = new Point(275, 225);
            btn3.Name = "btn3";
            btn3.Size = new Size(130, 105);
            btn3.TabIndex = 14;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            // 
            // btn2
            // 
            btn2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn2.Font = new Font("Poppins", 14F, FontStyle.Bold);
            btn2.Location = new Point(139, 225);
            btn2.Name = "btn2";
            btn2.Size = new Size(130, 105);
            btn2.TabIndex = 13;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            // 
            // btn1
            // 
            btn1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn1.Font = new Font("Poppins", 14F, FontStyle.Bold);
            btn1.Location = new Point(3, 225);
            btn1.Name = "btn1";
            btn1.Size = new Size(130, 105);
            btn1.TabIndex = 12;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            // 
            // btn_Mas
            // 
            btn_Mas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn_Mas.Font = new Font("Poppins", 14F, FontStyle.Bold);
            btn_Mas.Location = new Point(411, 114);
            btn_Mas.Name = "btn_Mas";
            btn_Mas.Size = new Size(130, 105);
            btn_Mas.TabIndex = 11;
            btn_Mas.Text = "+";
            btn_Mas.UseVisualStyleBackColor = true;
            // 
            // btn6
            // 
            btn6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn6.Font = new Font("Poppins", 14F, FontStyle.Bold);
            btn6.Location = new Point(275, 114);
            btn6.Name = "btn6";
            btn6.Size = new Size(130, 105);
            btn6.TabIndex = 10;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            // 
            // btn5
            // 
            btn5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn5.Font = new Font("Poppins", 14F, FontStyle.Bold);
            btn5.Location = new Point(139, 114);
            btn5.Name = "btn5";
            btn5.Size = new Size(130, 105);
            btn5.TabIndex = 9;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            // 
            // btn4
            // 
            btn4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn4.Font = new Font("Poppins", 14F, FontStyle.Bold);
            btn4.Location = new Point(3, 114);
            btn4.Name = "btn4";
            btn4.Size = new Size(130, 105);
            btn4.TabIndex = 8;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            // 
            // btn_Elim
            // 
            btn_Elim.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn_Elim.BackColor = Color.FromArgb(59, 70, 99);
            btn_Elim.Font = new Font("Poppins", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_Elim.ForeColor = Color.White;
            btn_Elim.Location = new Point(411, 3);
            btn_Elim.Name = "btn_Elim";
            btn_Elim.Size = new Size(130, 105);
            btn_Elim.TabIndex = 7;
            btn_Elim.Text = "Eliminar";
            btn_Elim.UseVisualStyleBackColor = false;
            // 
            // btn9
            // 
            btn9.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn9.Font = new Font("Poppins", 14F, FontStyle.Bold);
            btn9.Location = new Point(275, 3);
            btn9.Name = "btn9";
            btn9.Size = new Size(130, 105);
            btn9.TabIndex = 6;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            // 
            // btn8
            // 
            btn8.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn8.Font = new Font("Poppins", 14F, FontStyle.Bold);
            btn8.Location = new Point(139, 3);
            btn8.Name = "btn8";
            btn8.Size = new Size(130, 105);
            btn8.TabIndex = 5;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            // 
            // btn7
            // 
            btn7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btn7.Font = new Font("Poppins", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn7.Location = new Point(3, 3);
            btn7.Name = "btn7";
            btn7.Size = new Size(130, 105);
            btn7.TabIndex = 4;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            
            // 
            // Interfaz
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(59, 70, 99);
            ClientSize = new Size(624, 854);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label1);
            Name = "Interfaz";
            Text = "Interfaz";
          //  Load += Interfaz_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txBox_Result;
        private Panel panel1;
        private Panel panel2;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private Button btn7;
        private Button btn_Result;
        private Button btn_Limp;
        private Button btn_Mult;
        private Button btn_Div;
        private Button btn0;
        private Button btn_Punto;
        private Button btn_Menos;
        private Button btn3;
        private Button btn2;
        private Button btn1;
        private Button btn_Mas;
        private Button btn6;
        private Button btn5;
        private Button btn4;
        private Button btn_Elim;
        private Button btn9;
        private Button btn8;
    }
}
