using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Library
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static void ChangeTheme(string theme)
        {
            var dict = new ResourceDictionary();

            switch (theme)
            {
                case "Light":
                    dict.Source = new Uri("Themes/LightTheme.xaml", UriKind.Relative);
                    break;

                case "Dark":
                    dict.Source = new Uri("Themes/DarkTheme.xaml", UriKind.Relative);
                    break;
            }

            Application.Current.Resources.MergedDictionaries.Clear();
            Application.Current.Resources.MergedDictionaries.Add(dict);
        }

    }
}
