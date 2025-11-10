namespace BDconnetcion3000
{
    partial class MainMenu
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

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.sqlWindow = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.inserterBut = new System.Windows.Forms.Button();
            this.id = new System.Windows.Forms.TextBox();
            this.l1 = new System.Windows.Forms.Label();
            this.l2 = new System.Windows.Forms.Label();
            this.firstname = new System.Windows.Forms.TextBox();
            this.l3 = new System.Windows.Forms.Label();
            this.lastname = new System.Windows.Forms.TextBox();
            this.l4 = new System.Windows.Forms.Label();
            this.age = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.sqlWindow)).BeginInit();
            this.SuspendLayout();
            // 
            // sqlWindow
            // 
            this.sqlWindow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.sqlWindow.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(81)))), ((int)(((byte)(190)))), ((int)(((byte)(232)))));
            this.sqlWindow.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.sqlWindow.Location = new System.Drawing.Point(12, 14);
            this.sqlWindow.Name = "sqlWindow";
            this.sqlWindow.RowHeadersWidth = 51;
            this.sqlWindow.RowTemplate.Height = 24;
            this.sqlWindow.Size = new System.Drawing.Size(484, 357);
            this.sqlWindow.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(12, 377);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(153, 51);
            this.button1.TabIndex = 1;
            this.button1.Text = "Показать Табличу";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // inserterBut
            // 
            this.inserterBut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.inserterBut.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.inserterBut.Location = new System.Drawing.Point(575, 12);
            this.inserterBut.Name = "inserterBut";
            this.inserterBut.Size = new System.Drawing.Size(153, 51);
            this.inserterBut.TabIndex = 2;
            this.inserterBut.Text = "Добавить";
            this.inserterBut.UseVisualStyleBackColor = false;
            this.inserterBut.Click += new System.EventHandler(this.inserterBut_Click);
            // 
            // id
            // 
            this.id.Location = new System.Drawing.Point(579, 86);
            this.id.Name = "id";
            this.id.Size = new System.Drawing.Size(149, 22);
            this.id.TabIndex = 3;
            // 
            // l1
            // 
            this.l1.AutoSize = true;
            this.l1.Location = new System.Drawing.Point(502, 89);
            this.l1.Name = "l1";
            this.l1.Size = new System.Drawing.Size(18, 16);
            this.l1.TabIndex = 4;
            this.l1.Text = "id";
            // 
            // l2
            // 
            this.l2.AutoSize = true;
            this.l2.Location = new System.Drawing.Point(502, 136);
            this.l2.Name = "l2";
            this.l2.Size = new System.Drawing.Size(61, 16);
            this.l2.TabIndex = 6;
            this.l2.Text = "firstname";
            // 
            // firstname
            // 
            this.firstname.Location = new System.Drawing.Point(579, 130);
            this.firstname.Name = "firstname";
            this.firstname.Size = new System.Drawing.Size(149, 22);
            this.firstname.TabIndex = 5;
            // 
            // l3
            // 
            this.l3.AutoSize = true;
            this.l3.Location = new System.Drawing.Point(502, 177);
            this.l3.Name = "l3";
            this.l3.Size = new System.Drawing.Size(62, 16);
            this.l3.TabIndex = 8;
            this.l3.Text = "lastname";
            // 
            // lastname
            // 
            this.lastname.Location = new System.Drawing.Point(579, 174);
            this.lastname.Name = "lastname";
            this.lastname.Size = new System.Drawing.Size(149, 22);
            this.lastname.TabIndex = 7;
            // 
            // l4
            // 
            this.l4.AutoSize = true;
            this.l4.Location = new System.Drawing.Point(502, 215);
            this.l4.Name = "l4";
            this.l4.Size = new System.Drawing.Size(31, 16);
            this.l4.TabIndex = 10;
            this.l4.Text = "age";
            // 
            // age
            // 
            this.age.Location = new System.Drawing.Point(579, 212);
            this.age.Name = "age";
            this.age.Size = new System.Drawing.Size(149, 22);
            this.age.TabIndex = 9;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.button2.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button2.Location = new System.Drawing.Point(575, 264);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(153, 51);
            this.button2.TabIndex = 11;
            this.button2.Text = "Удалить";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button3.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button3.Location = new System.Drawing.Point(575, 332);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(153, 51);
            this.button3.TabIndex = 12;
            this.button3.Text = "Изменить";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // MainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(759, 442);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.l4);
            this.Controls.Add(this.age);
            this.Controls.Add(this.l3);
            this.Controls.Add(this.lastname);
            this.Controls.Add(this.l2);
            this.Controls.Add(this.firstname);
            this.Controls.Add(this.l1);
            this.Controls.Add(this.id);
            this.Controls.Add(this.inserterBut);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.sqlWindow);
            this.Name = "MainMenu";
            this.Text = "Нестеренко Н.А. не ну это я, а тут могла быть ваша реклама";
            ((System.ComponentModel.ISupportInitialize)(this.sqlWindow)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView sqlWindow;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button inserterBut;
        private System.Windows.Forms.TextBox id;
        private System.Windows.Forms.Label l1;
        private System.Windows.Forms.Label l2;
        private System.Windows.Forms.TextBox firstname;
        private System.Windows.Forms.Label l3;
        private System.Windows.Forms.TextBox lastname;
        private System.Windows.Forms.Label l4;
        private System.Windows.Forms.TextBox age;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
    }
}

