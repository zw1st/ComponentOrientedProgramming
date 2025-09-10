using ComponentOrientedProgramming.Exceptions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComponentOrientedProgramming.VisualComponents;

public partial class InputComponent : UserControl
{
    public event EventHandler SomethingChanged;


    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int? SelectedValue
    {
        set
        {
            if (value == null)
            {
                checkBox1.Checked = true;
                textBox1.Enabled = false;
            }
            else
            {
                checkBox1.Checked = false;
                textBox1.Enabled = true;
                if (!int.TryParse(value.ToString(), out var result)){
                    throw new WrongValueException();
                }
                textBox1.Text = result.ToString();
            }
        }
        get
        {
            if (checkBox1.Checked)
            {
                return null;
            }
            
            if (!checkBox1.Checked && string.IsNullOrEmpty(textBox1.Text))
            {
                throw new EmptyValueWithoutCheckBoxException();
            }
            if (!int.TryParse(textBox1.Text, out int result))
            {
                throw new WrongValueException();
            }
            return result;
        }
    }

    public InputComponent()
    {
        InitializeComponent();
 
        textBox1.TextChanged += CheckBoxCheckedChanged;
        checkBox1.CheckedChanged += CheckBoxCheckedChanged;
    }

    private void CheckBoxCheckedChanged(object sender, EventArgs e) // событие на изменение чекбокса
    {
        if (checkBox1.Checked)
        {
            textBox1.Enabled = false;
        }
        else
        {
            textBox1.Enabled = true;
        }
        SomethingChanged?.Invoke(this, EventArgs.Empty);
    }

    private void TextBoxValueChanged(object sender, EventArgs e) // событие на изменение значения текстбокса
    {
        SomethingChanged?.Invoke(this, EventArgs.Empty);
    }
}
