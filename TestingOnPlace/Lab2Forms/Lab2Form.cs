using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestingOnPlace.Entities;

namespace TestingOnPlace;

public partial class Lab2Form : Form
{
    private string _status;

    public Lab2Form(UserData data)
    {
        InitializeComponent();
        _status = (data.login == "admin" || data.login == "user") ? data.login : "unknown";
//        try
//        {
//            var extensions = LoadExtensions();
//            foreach (var extension in //выборка контролов для пункта меню«Справочники»)
//        {
//                var menu = new ToolStripMenuItem
//                {
//                    Text = //заголовок
//                подпункта меню
//                };
//                menu.Click += (sender, e) =>
//                {
//                    OpenControl(//передаем что потребуется);

//};
//                DirectoriesToolStripMenuItem.DropDownItems.Add(menu);
//            }
//            foreach (var extension in //выборка контролов для пункта меню
//        «Отчеты»)
//        {
//                _controls.Add(extension.Id, extension.Control);
//                var menu = new ToolStripMenuItem
//                {
//                    Text = //заголовок
//                подпункта меню
//                };
//                menu.Click += (sender, e) =>
//                {
//                    OpenControl(//передаем что потребуется);

//};
//                ReportsToolStripMenuItem.DropDownItems.Add(menu);
//            }
//        }
//        catch (Exception ex)
//        {
//            MessageBox.Show(ex.Message, "Ошибка при загрузке компонент",
//            MessageBoxButtons.OK, MessageBoxIcon.Error);
//        }
    }

//    private void OpenControl(//передаем что потребуется)
//{
//        //проверка, что такой контрол еще не был добавлен в TabControl
//        //получение UserControl
//        var tabPage = new TabPage
//        {
//            Location = new Point(4, 24),
//            Name = $"tabPage{title}",
//            Padding = new Padding(3),
//            Size = new Size(792, 398),
//            TabIndex = 0,
//            Text = title,
//            UseVisualStyleBackColor = true
//        };
//        tabPage.Controls.Add(UserControl);
//        tabControls.TabPages.Add(tabPage);
//    }
//    /// <summary>
//    /// Загрузка реализаций контрактов
//    /// </summary>
//    private static List<IComponentContract> LoadExtensions()
//    {
//        var contracts = new List<IComponentContract>();
//        string pluginsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins");

//        if (!Directory.Exists(pluginsPath))
//            Directory.CreateDirectory(pluginsPath);

//        // Загружаем все DLL из папки Plugins
//        foreach (string dllFile in Directory.GetFiles(pluginsPath, "*.dll"))
//        {
//            try
//            {
//                Assembly assembly = Assembly.LoadFrom(dllFile);

//                foreach (Type type in assembly.GetTypes())
//                {
//                    if (typeof(IComponentContract).IsAssignableFrom(type) &&
//                        !type.IsInterface && !type.IsAbstract)
//                    {
//                        IComponentContract contract = (IComponentContract)Activator.CreateInstance(type);
//                        contracts.Add(contract);
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                // Логируем ошибку, но продолжаем загрузку
//                Debug.WriteLine($"Ошибка загрузки {dllFile}: {ex.Message}");
//            }
//        }

//        return contracts;
//    }
//    /// <summary>
//    /// Закрытие вкладки
//    /// </summary>
//    private void TabControls_DoubleClick(object sender, EventArgs e)
//    {
//        if (tabControl1.SelectedTab is null)
//        {
//            return;
//        }
//        tabControl1.TabPages.Remove(tabControl1.SelectedTab);
//    }
}
