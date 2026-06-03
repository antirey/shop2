using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Shop.Forms
{
    public partial class ReferenceEditorForm : Form
    {
        private class RefDef
        {
            public string Title;
            public string Table;
            public string IdColumn;
            public string NameColumn;
            public string NameHeader;
            public List<string> UsedByTables;
            public List<string> UsedByColumns;
        }

        private readonly List<RefDef> _defs = new List<RefDef>();
        private RefDef _current;

        public ReferenceEditorForm()
        {
            InitializeComponent();
            BuildDefinitions();
            FillTableSelector();
        }

        private void BuildDefinitions()
        {
            _defs.Add(new RefDef
            {
                Title = "Категории",
                Table = "Categories",
                IdColumn = "CategoryId",
                NameColumn = "CategoryName",
                NameHeader = "Категория",
                UsedByTables = new List<string> { "Products" },
                UsedByColumns = new List<string> { "CategoryId" }
            });
            _defs.Add(new RefDef
            {
                Title = "Производители",
                Table = "Manufacturers",
                IdColumn = "ManufacturerId",
                NameColumn = "ManufacturerName",
                NameHeader = "Производитель",
                UsedByTables = new List<string> { "Products" },
                UsedByColumns = new List<string> { "ManufacturerId" }
            });
            _defs.Add(new RefDef
            {
                Title = "Поставщики",
                Table = "Suppliers",
                IdColumn = "SupplierId",
                NameColumn = "SupplierName",
                NameHeader = "Поставщик",
                UsedByTables = new List<string> { "Products" },
                UsedByColumns = new List<string> { "SupplierId" }
            });
            _defs.Add(new RefDef
            {
                Title = "Единицы измерения",
                Table = "Units",
                IdColumn = "UnitId",
                NameColumn = "UnitName",
                NameHeader = "Единица",
                UsedByTables = new List<string> { "Products" },
                UsedByColumns = new List<string> { "UnitId" }
            });
            _defs.Add(new RefDef
            {
                Title = "Статусы заказов",
                Table = "OrderStatuses",
                IdColumn = "StatusId",
                NameColumn = "StatusName",
                NameHeader = "Статус",
                UsedByTables = new List<string> { "Orders" },
                UsedByColumns = new List<string> { "StatusId" }
            });
            _defs.Add(new RefDef
            {
                Title = "Пункты выдачи",
                Table = "PickupPoints",
                IdColumn = "PickupPointId",
                NameColumn = "Address",
                NameHeader = "Адрес",
                UsedByTables = new List<string> { "Orders" },
                UsedByColumns = new List<string> { "PickupPointId" }
            });
            _defs.Add(new RefDef
            {
                Title = "Роли пользователей",
                Table = "Roles",
                IdColumn = "RoleId",
                NameColumn = "RoleName",
                NameHeader = "Роль",
                UsedByTables = new List<string> { "Users" },
                UsedByColumns = new List<string> { "RoleId" }
            });
        }

        private void FillTableSelector()
        {
            _tableBox.Items.Clear();
            foreach (RefDef d in _defs)
                _tableBox.Items.Add(d.Title);
            _tableBox.SelectedIndex = 0;
        }

        private void TableBox_Changed(object sender, EventArgs e)
        {
            int idx = _tableBox.SelectedIndex;
            if (idx < 0 || idx >= _defs.Count)
                return;
            _current = _defs[idx];
            _valueBox.Text = "";
            LoadGrid();
        }

        private void LoadGrid()
        {
            if (_current == null)
                return;
            try
            {
                string sql = "SELECT " + _current.IdColumn + " AS Id, " + _current.NameColumn + " AS Name FROM " + _current.Table + " ORDER BY " + _current.NameColumn + ";";
                DataTable t = DatabaseHelper.ExecuteQuery(sql);
                _grid.DataSource = t;
                if (_grid.Columns.Contains("Id"))
                {
                    _grid.Columns["Id"].HeaderText = "ID";
                    _grid.Columns["Id"].FillWeight = 20;
                }
                if (_grid.Columns.Contains("Name"))
                {
                    _grid.Columns["Name"].HeaderText = _current.NameHeader;
                    _grid.Columns["Name"].FillWeight = 80;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (_grid.CurrentRow == null)
                return;
            object val = _grid.CurrentRow.Cells["Name"].Value;
            if (val == null)
                _valueBox.Text = "";
            else
                _valueBox.Text = val.ToString();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (_current == null)
                return;
            string val = _valueBox.Text.Trim();
            if (val == "")
            {
                MessageBox.Show("Введите значение.");
                return;
            }
            try
            {
                string sql = "INSERT INTO " + _current.Table + " (" + _current.NameColumn + ") VALUES (@v);";
                DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter("@v", val));
                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (_current == null || _grid.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку.");
                return;
            }
            string val = _valueBox.Text.Trim();
            if (val == "")
            {
                MessageBox.Show("Введите значение.");
                return;
            }
            int id = (int)_grid.CurrentRow.Cells["Id"].Value;
            try
            {
                string sql = "UPDATE " + _current.Table + " SET " + _current.NameColumn + " = @v WHERE " + _current.IdColumn + " = @id;";
                DatabaseHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@v", val),
                    new SqlParameter("@id", id));
                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения: " + ex.Message);
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (_current == null || _grid.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку.");
                return;
            }
            int id = (int)_grid.CurrentRow.Cells["Id"].Value;

            if (MessageBox.Show("Удалить выбранную запись?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                for (int i = 0; i < _current.UsedByTables.Count; i++)
                {
                    string checkSql = "SELECT COUNT(*) FROM " + _current.UsedByTables[i] + " WHERE " + _current.UsedByColumns[i] + " = @id;";
                    int cnt = (int)DatabaseHelper.ExecuteScalar(checkSql, new SqlParameter("@id", id));
                    if (cnt > 0)
                    {
                        MessageBox.Show("Запись используется в таблице " + _current.UsedByTables[i] + " и не может быть удалена.");
                        return;
                    }
                }

                string sql = "DELETE FROM " + _current.Table + " WHERE " + _current.IdColumn + " = @id;";
                DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter("@id", id));
                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message);
            }
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
