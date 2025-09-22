using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComponentOrientedProgramming.VisualComponents;

public partial class ListOutput : UserControl
{
    public ListOutput()
    {
        InitializeComponent();
    }

    public void ConfigurateColumns((string, string, int, bool)[] rows)
    {
        dataGridView1.Columns.Clear();

        for (int i = 0; i < rows.Length; i++)
        {
            dataGridView1.Columns.Add(rows[i].Item1, rows[i].Item2);
            dataGridView1.Columns[i].Width = rows[i].Item3;
            dataGridView1.Columns[i].Visible = rows[i].Item4;
        }
    }

    public void FillRowWithValues<T>(List<T> values)
    {
        if (values == null || values.Count == 0)
            return;

        dataGridView1.Rows.Clear();

        foreach (T item in values) // строка с записью
        {
            int rowIndex = dataGridView1.Rows.Add();
            DataGridViewRow row = dataGridView1.Rows[rowIndex];

            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                if (!column.Visible)
                    continue;
                FieldInfo fieldInfo = typeof(T).GetField(column.Name);

                row.Cells[column.Index].Value = fieldInfo.GetValue(item);
            }
        }
    }

    public T GetValue<T>()
    {
        if (dataGridView1.CurrentRow == null)
            throw new InvalidOperationException("Нет выбранной строки");

        int rowIndex = dataGridView1.CurrentRow.Index;

        T result = Activator.CreateInstance<T>();

        FieldInfo[] fields = typeof(T).GetFields();

        foreach (DataGridViewColumn column in dataGridView1.Columns)
        {

            FieldInfo field = fields.FirstOrDefault(f => f.Name == column.Name);
            if (field != null)
            {

                object cellValue = dataGridView1.Rows[rowIndex].Cells[column.Index].Value;

                if (cellValue != null && cellValue != DBNull.Value)
                {
                    object convertedValue = Convert.ChangeType(cellValue, field.FieldType);
                    field.SetValue(result, convertedValue);
                }
                else
                {
                    field.SetValue(result, null);
                }
            }
        }

        return result;
    }



    public void ClearRows()
    {
        dataGridView1.Rows.Clear();
    }
}
