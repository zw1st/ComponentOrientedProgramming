using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TestingOnPlace.Infrastructure;

internal class LicenseWorker
{
    private 

    public bool LoadLicense()
    {
        try
        {
            if (!File.Exists(_licensePath))
                return CreateDefaultLicense();

            string encryptedData = File.ReadAllText(_licensePath);
            string jsonData = Decrypt(encryptedData);
            _license = JsonSerializer.Deserialize<License>(jsonData);

            return ValidateLicense();
        }
        catch
        {
            return false;
        }
    }

    private bool ValidateLicense()
    {
        return _license.ExpiryDate > DateTime.Now &&
               VerifySignature(_license);
    }
}
