namespace Tracker
{
    partial class FormMain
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
            buttonAdd = new Button();
            buttonEdit = new Button();
            buttonDelete = new Button();
            buttonClear = new Button();
            numericUpDown1 = new NumericUpDown();
            dataGridViewMain = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMain).BeginInit();
            SuspendLayout();
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(132, 502);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(137, 29);
            buttonAdd.TabIndex = 0;
            buttonAdd.Text = "Добавить расход";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonEdit
            // 
            buttonEdit.Location = new Point(319, 502);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(212, 29);
            buttonEdit.TabIndex = 1;
            buttonEdit.Text = "Редактировать выбранный";
            buttonEdit.UseVisualStyleBackColor = true;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(569, 502);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(179, 29);
            buttonDelete.TabIndex = 2;
            buttonDelete.Text = "Удалить выбранный";
            buttonDelete.UseVisualStyleBackColor = true;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(776, 502);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(226, 29);
            buttonClear.TabIndex = 3;
            buttonClear.Text = "Очистить все траты за месяц";
            buttonClear.UseVisualStyleBackColor = true;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(32, 135);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(150, 27);
            numericUpDown1.TabIndex = 4;
            // 
            // dataGridViewMain
            // 
            dataGridViewMain.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMain.Location = new Point(188, 93);
            dataGridViewMain.Name = "dataGridViewMain";
            dataGridViewMain.RowHeadersWidth = 51;
            dataGridViewMain.Size = new Size(794, 369);
            dataGridViewMain.TabIndex = 5;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1030, 568);
            Controls.Add(dataGridViewMain);
            Controls.Add(numericUpDown1);
            Controls.Add(buttonClear);
            Controls.Add(buttonDelete);
            Controls.Add(buttonEdit);
            Controls.Add(buttonAdd);
            Name = "FormMain";
            Text = "Главное окно";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMain).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonAdd;
        private Button buttonEdit;
        private Button buttonDelete;
        private Button buttonClear;
        private NumericUpDown numericUpDown1;
        private DataGridView dataGridViewMain;
    }
}
