namespace Temperature_Converter
{
    partial class frmTemp_con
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTemp_con));
            this.lblTemperature = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.txtTemperature = new System.Windows.Forms.TextBox();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.rbtnCelsius = new System.Windows.Forms.RadioButton();
            this.btnConvert = new System.Windows.Forms.Button();
            this.rbtnFahrenheit = new System.Windows.Forms.RadioButton();
            this.grpConversionType = new System.Windows.Forms.GroupBox();
            this.grpConversionType.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTemperature
            // 
            this.lblTemperature.AutoSize = true;
            this.lblTemperature.Font = new System.Drawing.Font("Arial Narrow", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemperature.Image = ((System.Drawing.Image)(resources.GetObject("lblTemperature.Image")));
            this.lblTemperature.Location = new System.Drawing.Point(53, 53);
            this.lblTemperature.Name = "lblTemperature";
            this.lblTemperature.Size = new System.Drawing.Size(109, 24);
            this.lblTemperature.TabIndex = 0;
            this.lblTemperature.Text = "Temperature:";
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Arial Narrow", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResult.Image = ((System.Drawing.Image)(resources.GetObject("lblResult.Image")));
            this.lblResult.Location = new System.Drawing.Point(53, 177);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(61, 24);
            this.lblResult.TabIndex = 0;
            this.lblResult.Text = "Result:";
            // 
            // txtTemperature
            // 
            this.txtTemperature.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTemperature.Location = new System.Drawing.Point(57, 92);
            this.txtTemperature.Name = "txtTemperature";
            this.txtTemperature.Size = new System.Drawing.Size(100, 29);
            this.txtTemperature.TabIndex = 1;
            // 
            // txtResult
            // 
            this.txtResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtResult.Location = new System.Drawing.Point(57, 210);
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(100, 29);
            this.txtResult.TabIndex = 1;
            // 
            // rbtnCelsius
            // 
            this.rbtnCelsius.AutoSize = true;
            this.rbtnCelsius.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("rbtnCelsius.BackgroundImage")));
            this.rbtnCelsius.Font = new System.Drawing.Font("Arial Narrow", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnCelsius.Location = new System.Drawing.Point(6, 21);
            this.rbtnCelsius.Name = "rbtnCelsius";
            this.rbtnCelsius.Size = new System.Drawing.Size(107, 28);
            this.rbtnCelsius.TabIndex = 2;
            this.rbtnCelsius.TabStop = true;
            this.rbtnCelsius.Text = "To Celsius";
            this.rbtnCelsius.UseVisualStyleBackColor = true;
            // 
            // btnConvert
            // 
            this.btnConvert.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnConvert.Font = new System.Drawing.Font("Arial Narrow", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConvert.Location = new System.Drawing.Point(267, 210);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(82, 32);
            this.btnConvert.TabIndex = 3;
            this.btnConvert.Text = "Convert";
            this.btnConvert.UseVisualStyleBackColor = true;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // rbtnFahrenheit
            // 
            this.rbtnFahrenheit.AutoSize = true;
            this.rbtnFahrenheit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("rbtnFahrenheit.BackgroundImage")));
            this.rbtnFahrenheit.Font = new System.Drawing.Font("Arial Narrow", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnFahrenheit.Location = new System.Drawing.Point(6, 55);
            this.rbtnFahrenheit.Name = "rbtnFahrenheit";
            this.rbtnFahrenheit.Size = new System.Drawing.Size(132, 28);
            this.rbtnFahrenheit.TabIndex = 2;
            this.rbtnFahrenheit.TabStop = true;
            this.rbtnFahrenheit.Text = "To Fahrenheit";
            this.rbtnFahrenheit.UseVisualStyleBackColor = true;
            // 
            // grpConversionType
            // 
            this.grpConversionType.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.grpConversionType.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("grpConversionType.BackgroundImage")));
            this.grpConversionType.Controls.Add(this.rbtnCelsius);
            this.grpConversionType.Controls.Add(this.rbtnFahrenheit);
            this.grpConversionType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.grpConversionType.Location = new System.Drawing.Point(207, 42);
            this.grpConversionType.Name = "grpConversionType";
            this.grpConversionType.Size = new System.Drawing.Size(200, 100);
            this.grpConversionType.TabIndex = 4;
            this.grpConversionType.TabStop = false;
            this.grpConversionType.Text = " ";
            // 
            // frmTemp_con
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(419, 334);
            this.Controls.Add(this.grpConversionType);
            this.Controls.Add(this.btnConvert);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.txtTemperature);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblTemperature);
            this.Name = "frmTemp_con";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Temperature Converter";
            this.grpConversionType.ResumeLayout(false);
            this.grpConversionType.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTemperature;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.TextBox txtTemperature;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.RadioButton rbtnCelsius;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.RadioButton rbtnFahrenheit;
        private System.Windows.Forms.GroupBox grpConversionType;
    }
}

