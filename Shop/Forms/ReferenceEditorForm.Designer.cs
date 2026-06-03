namespace Shop.Forms
{
    partial class ReferenceEditorForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this._tableLabel = new System.Windows.Forms.Label();
            this._tableBox = new System.Windows.Forms.ComboBox();
            this._grid = new System.Windows.Forms.DataGridView();
            this._valueLabel = new System.Windows.Forms.Label();
            this._valueBox = new System.Windows.Forms.TextBox();
            this._addButton = new System.Windows.Forms.Button();
            this._updateButton = new System.Windows.Forms.Button();
            this._deleteButton = new System.Windows.Forms.Button();
            this._closeButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.SuspendLayout();
            //
            // _tableLabel
            //
            this._tableLabel.AutoSize = true;
            this._tableLabel.Location = new System.Drawing.Point(15, 18);
            this._tableLabel.Name = "_tableLabel";
            this._tableLabel.Size = new System.Drawing.Size(70, 13);
            this._tableLabel.TabIndex = 0;
            this._tableLabel.Text = "Справочник:";
            //
            // _tableBox
            //
            this._tableBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._tableBox.Location = new System.Drawing.Point(100, 15);
            this._tableBox.Name = "_tableBox";
            this._tableBox.Size = new System.Drawing.Size(260, 21);
            this._tableBox.TabIndex = 1;
            this._tableBox.SelectedIndexChanged += new System.EventHandler(this.TableBox_Changed);
            //
            // _grid
            //
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._grid.Location = new System.Drawing.Point(15, 50);
            this._grid.MultiSelect = false;
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            this._grid.RowHeadersVisible = false;
            this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._grid.Size = new System.Drawing.Size(540, 320);
            this._grid.TabIndex = 2;
            this._grid.SelectionChanged += new System.EventHandler(this.Grid_SelectionChanged);
            //
            // _valueLabel
            //
            this._valueLabel.AutoSize = true;
            this._valueLabel.Location = new System.Drawing.Point(15, 385);
            this._valueLabel.Name = "_valueLabel";
            this._valueLabel.Size = new System.Drawing.Size(60, 13);
            this._valueLabel.TabIndex = 3;
            this._valueLabel.Text = "Значение:";
            //
            // _valueBox
            //
            this._valueBox.Location = new System.Drawing.Point(100, 382);
            this._valueBox.Name = "_valueBox";
            this._valueBox.Size = new System.Drawing.Size(455, 20);
            this._valueBox.TabIndex = 4;
            //
            // _addButton
            //
            this._addButton.Location = new System.Drawing.Point(15, 420);
            this._addButton.Name = "_addButton";
            this._addButton.Size = new System.Drawing.Size(120, 30);
            this._addButton.TabIndex = 5;
            this._addButton.Text = "Добавить";
            this._addButton.UseVisualStyleBackColor = true;
            this._addButton.Click += new System.EventHandler(this.AddButton_Click);
            //
            // _updateButton
            //
            this._updateButton.Location = new System.Drawing.Point(145, 420);
            this._updateButton.Name = "_updateButton";
            this._updateButton.Size = new System.Drawing.Size(140, 30);
            this._updateButton.TabIndex = 6;
            this._updateButton.Text = "Изменить выбранное";
            this._updateButton.UseVisualStyleBackColor = true;
            this._updateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            //
            // _deleteButton
            //
            this._deleteButton.Location = new System.Drawing.Point(295, 420);
            this._deleteButton.Name = "_deleteButton";
            this._deleteButton.Size = new System.Drawing.Size(140, 30);
            this._deleteButton.TabIndex = 7;
            this._deleteButton.Text = "Удалить выбранное";
            this._deleteButton.UseVisualStyleBackColor = true;
            this._deleteButton.Click += new System.EventHandler(this.DeleteButton_Click);
            //
            // _closeButton
            //
            this._closeButton.Location = new System.Drawing.Point(445, 420);
            this._closeButton.Name = "_closeButton";
            this._closeButton.Size = new System.Drawing.Size(110, 30);
            this._closeButton.TabIndex = 8;
            this._closeButton.Text = "Закрыть";
            this._closeButton.UseVisualStyleBackColor = true;
            this._closeButton.Click += new System.EventHandler(this.CloseButton_Click);
            //
            // ReferenceEditorForm
            //
            this.ClientSize = new System.Drawing.Size(570, 465);
            this.Controls.Add(this._closeButton);
            this.Controls.Add(this._deleteButton);
            this.Controls.Add(this._updateButton);
            this.Controls.Add(this._addButton);
            this.Controls.Add(this._valueBox);
            this.Controls.Add(this._valueLabel);
            this.Controls.Add(this._grid);
            this.Controls.Add(this._tableBox);
            this.Controls.Add(this._tableLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReferenceEditorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Редактор справочников";
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label _tableLabel;
        private System.Windows.Forms.ComboBox _tableBox;
        private System.Windows.Forms.DataGridView _grid;
        private System.Windows.Forms.Label _valueLabel;
        private System.Windows.Forms.TextBox _valueBox;
        private System.Windows.Forms.Button _addButton;
        private System.Windows.Forms.Button _updateButton;
        private System.Windows.Forms.Button _deleteButton;
        private System.Windows.Forms.Button _closeButton;
    }
}
