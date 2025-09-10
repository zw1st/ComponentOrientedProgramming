
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComponentOrientedProgramming;

public partial class SelectComponent : UserControl
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string SelectedValue
    {
        get => listBox1.SelectedItem?.ToString() ?? string.Empty;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                listBox1.SelectedIndex = -1;
            }
            else
            {
                int index = listBox1.FindStringExact(value);
                if (index != -1)
                    listBox1.SelectedIndex = index;
            }
        }
    }

    public event EventHandler SelectionChanged;

    public SelectComponent()
    {
        InitializeComponent();
        listBox1.SelectedIndexChanged += SelectComponent1_SelectionChanged;
    }



    public void FillWithUnicValues(List<string> values)
    {
        if (values == null)
            throw new ArgumentNullException(nameof(values));

        var addedItems = new HashSet<string>();

        listBox1.BeginUpdate();
        try
        {
            listBox1.Items.Clear();

            foreach (string value in values)
            {
                if (!string.IsNullOrEmpty(value) && addedItems.Add(value))
                {
                    listBox1.Items.Add(value);
                }
            }
        }
        finally
        {
            listBox1.EndUpdate();
        }
    }

    public void CleanListBox()
    {
        listBox1.Items.Clear();
        listBox1.SelectedIndex = -1;
    }

    private void SelectComponent1_SelectionChanged(object sender, EventArgs e)
    {
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }
}
