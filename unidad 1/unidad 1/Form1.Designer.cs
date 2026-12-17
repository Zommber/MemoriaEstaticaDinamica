namespace unidad_1
{
    partial class Form1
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
            titleLabel = new Label();
            subtitleLabel = new Label();
            staticDemoButton = new Button();
            dynamicDemoButton = new Button();
            comparisonButton = new Button();
            allTestsButton = new Button();
            clearButton = new Button();
            outputTextBox = new RichTextBox();
            statusLabel = new Label();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(18, 53, 91);
            titleLabel.Location = new Point(27, 20);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(510, 46);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Memoria estática vs. memoria dinámica";
            // 
            // subtitleLabel
            // 
            subtitleLabel.AutoSize = true;
            subtitleLabel.Font = new Font("Segoe UI", 10F);
            subtitleLabel.ForeColor = Color.FromArgb(94, 100, 114);
            subtitleLabel.Location = new Point(30, 70);
            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Size = new Size(625, 23);
            subtitleLabel.TabIndex = 1;
            subtitleLabel.Text = "Práctica 1.2 - Ejecuta cada caso y observa los resultados en el panel.";
            // 
            // staticDemoButton
            // 
            staticDemoButton.BackColor = Color.FromArgb(18, 53, 91);
            staticDemoButton.FlatAppearance.BorderSize = 0;
            staticDemoButton.FlatStyle = FlatStyle.Flat;
            staticDemoButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            staticDemoButton.ForeColor = Color.White;
            staticDemoButton.Location = new Point(29, 119);
            staticDemoButton.Name = "staticDemoButton";
            staticDemoButton.Size = new Size(218, 48);
            staticDemoButton.TabIndex = 2;
            staticDemoButton.Text = "1. Memoria estática";
            staticDemoButton.UseVisualStyleBackColor = false;
            staticDemoButton.Click += staticDemoButton_Click;
            // 
            // dynamicDemoButton
            // 
            dynamicDemoButton.BackColor = Color.FromArgb(31, 111, 139);
            dynamicDemoButton.FlatAppearance.BorderSize = 0;
            dynamicDemoButton.FlatStyle = FlatStyle.Flat;
            dynamicDemoButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dynamicDemoButton.ForeColor = Color.White;
            dynamicDemoButton.Location = new Point(261, 119);
            dynamicDemoButton.Name = "dynamicDemoButton";
            dynamicDemoButton.Size = new Size(218, 48);
            dynamicDemoButton.TabIndex = 3;
            dynamicDemoButton.Text = "2. Memoria dinámica";
            dynamicDemoButton.UseVisualStyleBackColor = false;
            dynamicDemoButton.Click += dynamicDemoButton_Click;
            // 
            // comparisonButton
            // 
            comparisonButton.BackColor = Color.FromArgb(42, 157, 143);
            comparisonButton.FlatAppearance.BorderSize = 0;
            comparisonButton.FlatStyle = FlatStyle.Flat;
            comparisonButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            comparisonButton.ForeColor = Color.White;
            comparisonButton.Location = new Point(493, 119);
            comparisonButton.Name = "comparisonButton";
            comparisonButton.Size = new Size(218, 48);
            comparisonButton.TabIndex = 4;
            comparisonButton.Text = "3. Comparar desempeño";
            comparisonButton.UseVisualStyleBackColor = false;
            comparisonButton.Click += comparisonButton_Click;
            // 
            // allTestsButton
            // 
            allTestsButton.BackColor = Color.FromArgb(233, 196, 106);
            allTestsButton.FlatAppearance.BorderSize = 0;
            allTestsButton.FlatStyle = FlatStyle.Flat;
            allTestsButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            allTestsButton.ForeColor = Color.FromArgb(18, 53, 91);
            allTestsButton.Location = new Point(725, 119);
            allTestsButton.Name = "allTestsButton";
            allTestsButton.Size = new Size(218, 48);
            allTestsButton.TabIndex = 5;
            allTestsButton.Text = "4. Ejecutar todo";
            allTestsButton.UseVisualStyleBackColor = false;
            allTestsButton.Click += allTestsButton_Click;
            // 
            // clearButton
            // 
            clearButton.BackColor = Color.FromArgb(94, 100, 114);
            clearButton.FlatAppearance.BorderSize = 0;
            clearButton.FlatStyle = FlatStyle.Flat;
            clearButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            clearButton.ForeColor = Color.White;
            clearButton.Location = new Point(957, 119);
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(124, 48);
            clearButton.TabIndex = 6;
            clearButton.Text = "Limpiar";
            clearButton.UseVisualStyleBackColor = false;
            clearButton.Click += clearButton_Click;
            // 
            // outputTextBox
            // 
            outputTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            outputTextBox.BackColor = Color.FromArgb(248, 250, 252);
            outputTextBox.BorderStyle = BorderStyle.FixedSingle;
            outputTextBox.Font = new Font("Consolas", 10.5F);
            outputTextBox.ForeColor = Color.FromArgb(31, 41, 55);
            outputTextBox.Location = new Point(29, 194);
            outputTextBox.Name = "outputTextBox";
            outputTextBox.ReadOnly = true;
            outputTextBox.Size = new Size(1052, 407);
            outputTextBox.TabIndex = 7;
            outputTextBox.Text = "Selecciona una demostración para ver los resultados.\n\n1. Memoria estática: arreglo de capacidad fija y redimensionamiento manual.\n2. Memoria dinámica: List<int>, crecimiento automático y referencias en Heap.\n3. Comparar desempeño: mediciones de creación, acceso e inserción.\n4. Ejecutar todo: ejecuta las tres pruebas consecutivamente.";
            // 
            // statusLabel
            // 
            statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            statusLabel.AutoSize = true;
            statusLabel.Font = new Font("Segoe UI", 9F);
            statusLabel.ForeColor = Color.FromArgb(94, 100, 114);
            statusLabel.Location = new Point(30, 620);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(326, 20);
            statusLabel.TabIndex = 8;
            statusLabel.Text = "Selecciona una demostración para comenzar.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1111, 663);
            Controls.Add(statusLabel);
            Controls.Add(outputTextBox);
            Controls.Add(clearButton);
            Controls.Add(allTestsButton);
            Controls.Add(comparisonButton);
            Controls.Add(dynamicDemoButton);
            Controls.Add(staticDemoButton);
            Controls.Add(subtitleLabel);
            Controls.Add(titleLabel);
            MinimumSize = new Size(900, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Práctica 1.2 - Memoria estática vs. dinámica";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private Label subtitleLabel;
        private Button staticDemoButton;
        private Button dynamicDemoButton;
        private Button comparisonButton;
        private Button allTestsButton;
        private Button clearButton;
        private RichTextBox outputTextBox;
        private Label statusLabel;
    }
}
