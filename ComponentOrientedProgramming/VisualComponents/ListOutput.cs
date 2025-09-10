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

    public void ConfigurateColumns(string[] headers, int[] widths, bool[] visibles, FieldInfo[] fieldInfos)
    {
        dataGridView1.Columns.Clear();
        if (!(headers.Length == widths.Length && visibles.Length == fieldInfos.Length && widths.Length == fieldInfos.Length))
        {
            return;
        }

        for (int i = 0; i < headers.Length; i++)
        {
            dataGridView1.Columns.Add(fieldInfos[i].Name, headers[i]);
            dataGridView1.Columns[i].Width = widths[i];
            dataGridView1.Columns[i].Visible = visibles[i];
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




    public void ClearRows()
    {
        dataGridView1.Rows.Clear();
    }
}
