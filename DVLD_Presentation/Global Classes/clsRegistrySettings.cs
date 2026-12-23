using System;
using System.Windows.Forms;
using Microsoft.Win32;
namespace DVLD_Presentation.Global_Classes
{
    public class clsRegistrySettings
    {
        private const string KeyPath = @"SOFTWARE\DVLDUserNameAndPassword";

        public static bool SaveCredentials(string username, string password)
        {
            try
            {
                using (RegistryKey Key = Registry.CurrentUser.CreateSubKey(KeyPath))
                {
                    Key.SetValue("username", username);
                    Key.SetValue("password", password);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occured:{ex.Message}");
                return false;
            }
        }

        private static String GetStoredValue(string valueName)
        {
            try
            {
                using (RegistryKey Key = Registry.CurrentUser.OpenSubKey(KeyPath))
                {
                    if (Key != null)
                    {
                         return Key.GetValue(valueName, "").ToString();
                    }
                }
                return "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occured:{ex.Message}");
                return "";
            }
        }

        public static string GetPassword()
        {
            return GetStoredValue("password");
        }
        public static string GetUsername()
        {
            return GetStoredValue("username");
        }

        public static bool DeleteCredentials()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(KeyPath, true))
                {
                    if (key != null)
                    {
                        key.DeleteValue("username", false);
                        key.DeleteValue("password", false);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occured:{ex.Message}");
            }
           return false;
        }
    }
}
