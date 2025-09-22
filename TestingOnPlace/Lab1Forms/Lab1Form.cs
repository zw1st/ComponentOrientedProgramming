using System.Reflection;

namespace TestingOnPlace;

public partial class Lab1Form : Form
{
    public Lab1Form()
    {
        InitializeComponent();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        List<string> list = new List<string>() { "123", "test", "", null, "123", "test", "unic", "another unic" };
        selectComponent1.FillWithUnicValues(list);
    }

    private void button2_Click(object sender, EventArgs e)
    {
        selectComponent1.CleanListBox();
    }

    private void button3_Click(object sender, EventArgs e)
    {
        inputComponent1.SelectedValue = null;
    }

    private void button4_Click(object sender, EventArgs e)
    {
        label1.Text = inputComponent1.SelectedValue.ToString();
    }

    private void button5_Click(object sender, EventArgs e)
    {
        List<Human> humans = new List<Human>();
        humans.Add(new Human("alex", "maximoff", 20));
        humans.Add(new Human("test", "testov", 30));


        listOutput1.FillRowWithValues(humans);
    }

    private void button6_Click(object sender, EventArgs e)
    {
        string[] headers = ["cnjk,", "dddd", "wertyu"];
        string[] names = ["Name", "Surname", "Age"];
        int[] widths = [150, 150, 150];
        bool[] visibles = [true, true, true];
        (string, string, int, bool)[] rows = new (string, string, int, bool)[headers.Length];
        for (int i = 0; i < visibles.Length; i++)
        {
            rows[i] = (names[i], headers[i], widths[i], visibles[i]);
        }
        listOutput1.ConfigurateColumns([]);
    }

    private void button7_Click(object sender, EventArgs e)
    {
        listOutput1.ClearRows();
    }

    private void button8_Click(object sender, EventArgs e)
    {
        var obj = listOutput1.GetValue<Human>();
        label2.Text = obj.Name + " " + obj.Surname + " " + obj.Age;
    }
}
