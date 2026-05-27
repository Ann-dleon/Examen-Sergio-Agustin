namespace Examen_Sergio_Agustin
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.TextNota1 = new System.Windows.Forms.TextBox();
            this.TextNota2 = new System.Windows.Forms.TextBox();
            this.TextNota3 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(107, 140);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(93, 43);
            this.button1.TabIndex = 0;
            this.button1.Text = "Calcular";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // TextNota1
            // 
            this.TextNota1.Location = new System.Drawing.Point(231, 88);
            this.TextNota1.Name = "TextNota1";
            this.TextNota1.Size = new System.Drawing.Size(108, 20);
            this.TextNota1.TabIndex = 1;
            // 
            // TextNota2
            // 
            this.TextNota2.Location = new System.Drawing.Point(231, 152);
            this.TextNota2.Name = "TextNota2";
            this.TextNota2.Size = new System.Drawing.Size(108, 20);
            this.TextNota2.TabIndex = 2;
            // 
            // TextNota3
            // 
            this.TextNota3.Location = new System.Drawing.Point(231, 218);
            this.TextNota3.Name = "TextNota3";
            this.TextNota3.Size = new System.Drawing.Size(108, 20);
            this.TextNota3.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.TextNota3);
            this.Controls.Add(this.TextNota2);
            this.Controls.Add(this.TextNota1);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox TextNota1;
        private System.Windows.Forms.TextBox TextNota2;
        private System.Windows.Forms.TextBox TextNota3;
    }
}

