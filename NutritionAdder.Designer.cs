
using System.Drawing.Text;

namespace FoodAdder
{
    partial class NutritionAdder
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NutritionAdder));
            FoodTable = new DataGridView();
            label1 = new Label();
            selectBox = new ComboBox();
            label2 = new Label();
            saveChanges = new Button();
            DiscardChanges = new Button();
            AddValue = new Button();
            browsePath = new Button();
            filePath = new TextBox();
            label8 = new Label();
            IdTx = new TextBox();
            DeleteEntry = new Button();
            picture = new PictureBox();
            Import = new Button();
            nutrientTable = new TableLayoutPanel();
            SelectLang = new Button();
            sumToOne = new Button();
            ((System.ComponentModel.ISupportInitialize)FoodTable).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picture).BeginInit();
            SuspendLayout();
            // 
            // FoodTable
            // 
            FoodTable.AllowUserToAddRows = false;
            FoodTable.AllowUserToDeleteRows = false;
            FoodTable.AllowUserToResizeRows = false;
            FoodTable.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            FoodTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            FoodTable.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            FoodTable.BackgroundColor = Color.DarkSlateBlue;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 7F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            FoodTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            FoodTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 7F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            FoodTable.DefaultCellStyle = dataGridViewCellStyle2;
            FoodTable.EditMode = DataGridViewEditMode.EditOnEnter;
            FoodTable.Location = new Point(12, 30);
            FoodTable.MaximumSize = new Size(750, 9000);
            FoodTable.MultiSelect = false;
            FoodTable.Name = "FoodTable";
            FoodTable.RowHeadersVisible = false;
            FoodTable.ScrollBars = ScrollBars.Vertical;
            FoodTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            FoodTable.Size = new Size(392, 305);
            FoodTable.TabIndex = 0;
            FoodTable.CellValueChanged += updateFromCell;
            FoodTable.SelectionChanged += FoodTable_SelectionChanged;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(583, 9);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 2;
            label1.Text = "Item Name";
            // 
            // selectBox
            // 
            selectBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            selectBox.AutoCompleteMode = AutoCompleteMode.Append;
            selectBox.AutoCompleteSource = AutoCompleteSource.ListItems;
            selectBox.FormattingEnabled = true;
            selectBox.Location = new Point(417, 30);
            selectBox.Name = "selectBox";
            selectBox.Size = new Size(236, 23);
            selectBox.TabIndex = 3;
            selectBox.SelectedIndexChanged += SelectBox_SelectedIndexChanged;
            selectBox.TextChanged += SelectBox_TextChanged;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(417, 56);
            label2.Name = "label2";
            label2.Size = new Size(172, 25);
            label2.TabIndex = 4;
            label2.Text = "Nutritional Values";
            // 
            // saveChanges
            // 
            saveChanges.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            saveChanges.Enabled = false;
            saveChanges.Location = new Point(629, 295);
            saveChanges.Name = "saveChanges";
            saveChanges.Size = new Size(103, 40);
            saveChanges.TabIndex = 7;
            saveChanges.Text = "Save";
            saveChanges.UseVisualStyleBackColor = true;
            saveChanges.Click += SaveChanges;
            // 
            // DiscardChanges
            // 
            DiscardChanges.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            DiscardChanges.Enabled = false;
            DiscardChanges.Location = new Point(417, 295);
            DiscardChanges.Name = "DiscardChanges";
            DiscardChanges.Size = new Size(100, 40);
            DiscardChanges.TabIndex = 19;
            DiscardChanges.Text = "Discard";
            DiscardChanges.UseVisualStyleBackColor = true;
            DiscardChanges.Click += DiscardChanges_Click;
            // 
            // AddValue
            // 
            AddValue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AddValue.Enabled = false;
            AddValue.Location = new Point(659, 30);
            AddValue.Name = "AddValue";
            AddValue.Size = new Size(80, 23);
            AddValue.TabIndex = 20;
            AddValue.Text = "Add";
            AddValue.UseVisualStyleBackColor = true;
            AddValue.Click += AddValue_Click;
            // 
            // browsePath
            // 
            browsePath.Location = new Point(12, 4);
            browsePath.Name = "browsePath";
            browsePath.Size = new Size(107, 23);
            browsePath.TabIndex = 24;
            browsePath.Text = "Browse Filepath";
            browsePath.UseVisualStyleBackColor = true;
            browsePath.Click += browsePath_Click;
            // 
            // filePath
            // 
            filePath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            filePath.Location = new Point(125, 4);
            filePath.MaximumSize = new Size(637, 20);
            filePath.Name = "filePath";
            filePath.Size = new Size(200, 20);
            filePath.TabIndex = 25;
            filePath.Text = "Path to kubejs folder";
            filePath.TextChanged += filePath_TextChanged;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F);
            label8.Location = new Point(595, 69);
            label8.Name = "label8";
            label8.Size = new Size(61, 21);
            label8.TabIndex = 26;
            label8.Text = "Item Id:";
            // 
            // IdTx
            // 
            IdTx.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            IdTx.Location = new Point(595, 93);
            IdTx.Name = "IdTx";
            IdTx.Size = new Size(137, 23);
            IdTx.TabIndex = 27;
            // 
            // DeleteEntry
            // 
            DeleteEntry.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            DeleteEntry.Enabled = false;
            DeleteEntry.Location = new Point(523, 295);
            DeleteEntry.Name = "DeleteEntry";
            DeleteEntry.Size = new Size(100, 40);
            DeleteEntry.TabIndex = 28;
            DeleteEntry.Text = "Delete";
            DeleteEntry.UseVisualStyleBackColor = true;
            DeleteEntry.Click += DeleteEntry_Click;
            // 
            // picture
            // 
            picture.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picture.Image = Properties.Resources.wife;
            picture.InitialImage = Properties.Resources.wife;
            picture.Location = new Point(595, 122);
            picture.Name = "picture";
            picture.Size = new Size(137, 137);
            picture.SizeMode = PictureBoxSizeMode.StretchImage;
            picture.TabIndex = 29;
            picture.TabStop = false;
            // 
            // Import
            // 
            Import.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Import.Location = new Point(417, 3);
            Import.Name = "Import";
            Import.Size = new Size(160, 23);
            Import.TabIndex = 30;
            Import.Text = "Import from kubejs log";
            Import.UseVisualStyleBackColor = true;
            Import.Click += Import_Click;
            // 
            // nutrientTable
            // 
            nutrientTable.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            nutrientTable.AutoScroll = true;
            nutrientTable.BackColor = SystemColors.ControlDark;
            nutrientTable.ColumnCount = 2;
            nutrientTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            nutrientTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            nutrientTable.Location = new Point(423, 93);
            nutrientTable.Name = "nutrientTable";
            nutrientTable.Size = new Size(166, 196);
            nutrientTable.TabIndex = 31;
            // 
            // SelectLang
            // 
            SelectLang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            SelectLang.Location = new Point(331, 4);
            SelectLang.Name = "SelectLang";
            SelectLang.Size = new Size(73, 23);
            SelectLang.TabIndex = 32;
            SelectLang.Text = "Set lang.";
            SelectLang.UseVisualStyleBackColor = true;
            SelectLang.Click += SetLang_Click;
            // 
            // sumToOne
            // 
            sumToOne.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            sumToOne.Enabled = false;
            sumToOne.Location = new Point(595, 265);
            sumToOne.Name = "sumToOne";
            sumToOne.Size = new Size(137, 24);
            sumToOne.TabIndex = 33;
            sumToOne.Text = "Sum values to one";
            sumToOne.UseVisualStyleBackColor = true;
            sumToOne.Click += sumToOne_Click;
            // 
            // NutritionAdder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(744, 352);
            Controls.Add(sumToOne);
            Controls.Add(SelectLang);
            Controls.Add(nutrientTable);
            Controls.Add(Import);
            Controls.Add(picture);
            Controls.Add(DeleteEntry);
            Controls.Add(IdTx);
            Controls.Add(label8);
            Controls.Add(filePath);
            Controls.Add(browsePath);
            Controls.Add(AddValue);
            Controls.Add(DiscardChanges);
            Controls.Add(saveChanges);
            Controls.Add(label2);
            Controls.Add(selectBox);
            Controls.Add(label1);
            Controls.Add(FoodTable);
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Name = "NutritionAdder";
            Text = "Nutrition Adder";
            FormClosing += NutritionAdder_FormClosing;
            KeyDown += keyDownHandler;
            ((System.ComponentModel.ISupportInitialize)FoodTable).EndInit();
            ((System.ComponentModel.ISupportInitialize)picture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView FoodTable;
        private Label label1;
        private ComboBox selectBox;
        private Label label2;
        private Button saveChanges;
        private Button DiscardChanges;
        private Button AddValue;
        private Button browsePath;
        private TextBox filePath;
        private Label label8;
        private TextBox IdTx;
        private Button DeleteEntry;
        private PictureBox picture;
        private Button Import;
        private TableLayoutPanel nutrientTable;
        private Button SelectLang;
        private Button sumToOne;
    }
}
