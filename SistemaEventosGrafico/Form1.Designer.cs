namespace SistemaEventosGrafico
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
            dgvAsistentes = new DataGridView();
            txtDoc = new TextBox();
            txtNom = new TextBox();
            txtApe = new TextBox();
            txtCorreo = new TextBox();
            btnRegistrar = new Button();
            btnEliminar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAsistentes).BeginInit();
            SuspendLayout();
            // 
            // dgvAsistentes
            // 
            dgvAsistentes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAsistentes.Location = new Point(412, 32);
            dgvAsistentes.Name = "dgvAsistentes";
            dgvAsistentes.RowHeadersWidth = 51;
            dgvAsistentes.Size = new Size(358, 339);
            dgvAsistentes.TabIndex = 0;
            // 
            // txtDoc
            // 
            txtDoc.Location = new Point(105, 32);
            txtDoc.Name = "txtDoc";
            txtDoc.Size = new Size(229, 27);
            txtDoc.TabIndex = 1;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(105, 92);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(229, 27);
            txtNom.TabIndex = 2;
            // 
            // txtApe
            // 
            txtApe.Location = new Point(105, 164);
            txtApe.Name = "txtApe";
            txtApe.Size = new Size(229, 27);
            txtApe.TabIndex = 3;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(105, 237);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(229, 27);
            txtCorreo.TabIndex = 4;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(23, 398);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(218, 29);
            btnRegistrar.TabIndex = 5;
            btnRegistrar.Text = "Registrar Asistente";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(552, 398);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(218, 29);
            btnEliminar.TabIndex = 6;
            btnEliminar.Text = "Eliminar Asistente";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 35);
            label1.Name = "label1";
            label1.Size = new Size(87, 20);
            label1.TabIndex = 7;
            label1.Text = "Documento";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 95);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 8;
            label2.Text = "Nombres";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 167);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 9;
            label3.Text = "Apellidos";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 240);
            label4.Name = "label4";
            label4.Size = new Size(54, 20);
            label4.TabIndex = 10;
            label4.Text = "Correo";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnEliminar);
            Controls.Add(btnRegistrar);
            Controls.Add(txtCorreo);
            Controls.Add(txtApe);
            Controls.Add(txtNom);
            Controls.Add(txtDoc);
            Controls.Add(dgvAsistentes);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvAsistentes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvAsistentes;
        private TextBox txtDoc;
        private TextBox txtNom;
        private TextBox txtApe;
        private TextBox txtCorreo;
        private Button btnRegistrar;
        private Button btnEliminar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
