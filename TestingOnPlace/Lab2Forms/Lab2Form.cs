using ComponentOrientedProgramming;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestingOnPlace.Entities;
using TestingOnPlace.Infrastructure;

namespace TestingOnPlace;

public partial class Lab2Form : Form
{
	private readonly UserData _userData;
	private readonly IConfiguration _config;
	private readonly LicenseManager _licenseManager;
	private readonly Dictionary<string, IComponentContract> _loadedComponents = new Dictionary<string, IComponentContract>();
	private TabControl _tabControl;

	public Lab2Form(UserData userData)
	{
		_userData = userData;
		_config = LoadConfiguration();
		_licenseManager = new LicenseManager();

		InitializeComponent();
		SetupCustomComponents();
		SetupForm();
		LoadAvailableComponents();
	}

	private void SetupCustomComponents()
	{
		var menuStrip = new MenuStrip();
		var directoriesMenu = new ToolStripMenuItem("Справочники");
		var reportsMenu = new ToolStripMenuItem("Отчеты");
		var exitMenu = new ToolStripMenuItem("Выход");

		exitMenu.Click += (s, e) => this.Close();

		menuStrip.Items.AddRange(new ToolStripItem[] { directoriesMenu, reportsMenu, exitMenu });
		this.MainMenuStrip = menuStrip;

		// Создаем TabControl для компонентов
		_tabControl = new TabControl
		{
			Dock = DockStyle.Fill,
			Location = new Point(0, menuStrip.Height),
			Size = new Size(1000, 700 - menuStrip.Height)
		};
		_tabControl.MouseDoubleClick += TabControl_MouseDoubleClick;

		this.Controls.AddRange(new Control[] { menuStrip, _tabControl });
	}

	private void SetupForm()
	{
		string licensePath = "license.txt";
		if (!_licenseManager.LoadLicense(licensePath))
		{
			MessageBox.Show("Ошибка загрузки лицензии", "Ошибка",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
			this.Close();
			return;
		}
	}

	private void LoadAvailableComponents()
	{
		try
		{
			// Получаем разрешенные компоненты для текущего пользователя
			var allowedComponents = _licenseManager.GetAllowedComponents(_userData.login);

			// Загружаем компоненты через рефлексию
			var pluginsDirectory = _config["ComponentSettings:PluginsDirectory"];
			var allComponents = LoadComponentsFromDirectory(pluginsDirectory);

			// Фильтруем по разрешенным и добавляем в меню
			foreach (var component in allComponents)
			{
				if (allowedComponents.Contains(component.Id))
				{
					_loadedComponents.Add(component.Id, component);
					AddComponentToMenu(component);
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show($"Ошибка загрузки компонентов: {ex.Message}", "Ошибка",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	private List<IComponentContract> LoadComponentsFromDirectory(string directoryPath)
	{
		var components = new List<IComponentContract>();

		if (!Directory.Exists(directoryPath))
		{
			MessageBox.Show($"Папка с компонентами не найдена: {directoryPath}", "Ошибка",
				MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return components;
		}

		foreach (string dllPath in Directory.GetFiles(directoryPath, "*.dll"))
		{
			try
			{
				Assembly assembly = Assembly.LoadFrom(dllPath);

				foreach (Type type in assembly.GetTypes())
				{
					if (typeof(IComponentContract).IsAssignableFrom(type) &&
						!type.IsInterface && !type.IsAbstract)
					{
						IComponentContract component = (IComponentContract)Activator.CreateInstance(type);
						components.Add(component);
					}
				}
			}
			catch (Exception ex)
			{
				Debug.WriteLine($"Ошибка загрузки {dllPath}: {ex.Message}");
			}
		}

		return components;
	}

	private void AddComponentToMenu(IComponentContract component)
	{
		var menuItem = new ToolStripMenuItem
		{
			Text = component.Name,
			Tag = component.Id
		};

		menuItem.Click += (sender, e) => OpenComponent(component);

		// Распределяем по категориям меню
		var mainMenu = this.MainMenuStrip;
		ToolStripMenuItem targetMenu = component.ComponentType switch
		{
			"Справочники" => (ToolStripMenuItem)mainMenu.Items[0], // Справочники
			"Отчеты" => (ToolStripMenuItem)mainMenu.Items[1],      // Отчеты
			_ => (ToolStripMenuItem)mainMenu.Items[0]              // По умолчанию в Справочники
		};

		targetMenu.DropDownItems.Add(menuItem);
	}

	private void OpenComponent(IComponentContract component)
	{
		// Проверяем, не открыт ли уже компонент
		string tabName = $"tab_{component.Id}";
		foreach (TabPage tab in _tabControl.TabPages)
		{
			if (tab.Name == tabName)
			{
				_tabControl.SelectedTab = tab;
				return;
			}
		}

		// Создаем новую вкладку
		try
		{
			var userControl = component.GetUserControl();
			userControl.Dock = DockStyle.Fill;

			var tabPage = new TabPage
			{
				Name = tabName,
				Text = component.Name,
				Tag = component.Id
			};

			tabPage.Controls.Add(userControl);
			_tabControl.TabPages.Add(tabPage);
			_tabControl.SelectedTab = tabPage;
		}
		catch (Exception ex)
		{
			MessageBox.Show($"Ошибка создания компонента: {ex.Message}", "Ошибка",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	private void TabControl_MouseDoubleClick(object sender, MouseEventArgs e)
	{
		// Закрытие вкладки по двойному клику
		if (_tabControl.SelectedTab != null)
		{
			_tabControl.TabPages.Remove(_tabControl.SelectedTab);
		}
	}

	private IConfiguration LoadConfiguration()
	{
		// Загрузка appsettings.json
		var builder = new ConfigurationBuilder()
			.AddJsonFile("C:\\Users\\user\\source\\repos\\ComponentOrientedProgramming\\TestingOnPlace\\appsettings.json", optional: false);

		return builder.Build();
	}
}
