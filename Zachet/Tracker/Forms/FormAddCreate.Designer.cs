namespace Tracker.Forms
{
    partial class FormAddCreate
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
            textBoxName = new TextBox();
            numericUpDownSum = new NumericUpDown();
            comboBoxCategory = new ComboBox();
            dateTimePickerDate = new DateTimePicker();
            checkBoxIsAlways = new CheckBox();
            buttonOk = new Button();
            buttonCancel = new Button();
            labelMain = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSum).BeginInit();
            SuspendLayout();
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(260, 90);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(250, 27);
            textBoxName.TabIndex = 0;
            // 
            // numericUpDownSum
            // 
            numericUpDownSum.Location = new Point(260, 155);
            numericUpDownSum.Name = "numericUpDownSum";
            numericUpDownSum.Size = new Size(250, 27);
            numericUpDownSum.TabIndex = 1;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(260, 215);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(250, 28);
            comboBoxCategory.TabIndex = 3;
            // 
            // dateTimePickerDate
            // 
            dateTimePickerDate.Location = new Point(260, 280);
            dateTimePickerDate.Name = "dateTimePickerDate";
            dateTimePickerDate.Size = new Size(250, 27);
            dateTimePickerDate.TabIndex = 4;
            // 
            // checkBoxIsAlways
            // 
            checkBoxIsAlways.AutoSize = true;
            checkBoxIsAlways.Location = new Point(316, 340);
            checkBoxIsAlways.Name = "checkBoxIsAlways";
            checkBoxIsAlways.Size = new Size(170, 24);
            checkBoxIsAlways.TabIndex = 5;
            checkBoxIsAlways.Text = "Обязательная трата";
            checkBoxIsAlways.UseVisualStyleBackColor = true;
            // 
            // buttonOk
            // 
            buttonOk.Location = new Point(235, 390);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(94, 29);
            buttonOk.TabIndex = 6;
            buttonOk.Text = "Сохранить";
            buttonOk.UseVisualStyleBackColor = true;
            buttonOk.Click += buttonOk_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(448, 390);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(94, 29);
            buttonCancel.TabIndex = 7;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // labelMain
            // 
            labelMain.AutoSize = true;
            labelMain.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelMain.Location = new Point(189, 31);
            labelMain.Name = "labelMain";
            labelMain.Size = new Size(403, 31);
            labelMain.TabIndex = 8;
            labelMain.Text = "Добавление/Редактировани расхода";
            // 
            // FormAddCreate
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelMain);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOk);
            Controls.Add(checkBoxIsAlways);
            Controls.Add(dateTimePickerDate);
            Controls.Add(comboBoxCategory);
            Controls.Add(numericUpDownSum);
            Controls.Add(textBoxName);
            Name = "FormAddCreate";
            Text = "Добавление/Редактирование расхода";
            ((System.ComponentModel.ISupportInitialize)numericUpDownSum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxName;
        private NumericUpDown numericUpDownSum;
        private ComboBox comboBoxCategory;
        private DateTimePicker dateTimePickerDate;
        private CheckBox checkBoxIsAlways;
        private Button buttonOk;
        private Button buttonCancel;
        private Label labelMain;
    }
}