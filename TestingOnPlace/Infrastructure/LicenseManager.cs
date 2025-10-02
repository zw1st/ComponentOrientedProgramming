using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TestingOnPlace.Infrastructure;

public class LicenseManager
{
	private readonly Dictionary<string, List<string>> _licenseData = new Dictionary<string, List<string>>();

	public bool LoadLicense(string licensePath)
	{
		try
		{
			if (!File.Exists(licensePath))
			{
				MessageBox.Show($"Файл лицензии не найден: {licensePath}");
				return false;
			}

			string[] lines = File.ReadAllLines(licensePath);

			foreach (string line in lines)
			{
				if (string.IsNullOrWhiteSpace(line)) continue;

				string[] parts = line.Split(':');
				if (parts.Length == 2)
				{
					string role = parts[0].Trim();
					string[] components = parts[1].Split(',')
						.Select(c => c.Trim())
						.Where(c => !string.IsNullOrEmpty(c))
						.ToArray();

					_licenseData[role] = components.ToList();
				}
			}

			MessageBox.Show($"Загружено ролей: {_licenseData.Count}");
			return true;
		}
		catch (Exception ex)
		{
			MessageBox.Show($"Ошибка загрузки лицензии: {ex.Message}");
			return false;
		}
	}

	public List<string> GetAllowedComponents(string role)
	{
		if (_licenseData.ContainsKey(GetRoleByUsername(role)))
			return _licenseData[GetRoleByUsername(role)];

		// Если роль не найдена, возвращаем минимальный доступ
		return _licenseData.ContainsKey("minimal") ? _licenseData["minimal"] : new List<string>();
	}

	public string GetRoleByUsername(string username)
	{
		// Простой маппинг логин → роль
		return username.ToLower() switch
		{
			"admin" => "advanced",
			"user" => "basic",
			_ => "minimal"
		};
	}
}