using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace лаба_2._3
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private VacumeCleaner _vacumeCleaner;
        public class VacumeCleaner 
        {
           public string Name { get; set; }
           public string Type { get; set; }
            public double Price { get; set; }



            public VacumeCleaner()
            {
                Name = string.Empty;
                Type = string.Empty;
                Price = 0;

            }
            public VacumeCleaner(string name,string type,double price)
            {
                Name=name;
                Type = type;
                Price = price;
            }

            public override string ToString()
            {
                return $"{Name} , {Type} ,{Price}";
            }



        }

        public MainWindow()
        {
            InitializeComponent();
            comboBox1.Items.Add("Струйный");
            comboBox1.Items.Add("Матричный");
            comboBox1.Items.Add("Лазерный");
        }
        

       

        private void ComboBox1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
        }

        

        private void SliderSum_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (lableSum != null && sliderSum != null)
            {
                lableSum.Content = $"${sliderSum.Value:F2}";
            }
        }

        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Заполните модель и выберите тип!");
                return;

            }
            else
            {
                string name = txtName.Text;
                string type = comboBox1.SelectedItem.ToString();
                double price =  Convert.ToDouble(sliderSum.Value);

                var vacum  = new VacumeCleaner(name ,type,price );
                vacumCleaners.Items.Add(vacum);
            }
        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(vacumCleaners.SelectedItem != null)
            {
                
                _vacumeCleaner  =vacumCleaners.SelectedItem as VacumeCleaner;
                txtName.Text = _vacumeCleaner.Name;
                comboBox1.Text = _vacumeCleaner.Type;
                sliderSum.Value = _vacumeCleaner.Price;
            }
        }

        private void removebtn_Click(object sender, RoutedEventArgs e)
        {
            if (vacumCleaners.SelectedItem == null) {
                MessageBox.Show("Выберите элемент!");
                return;

            }
            else
            {
                vacumCleaners.Items.Remove(vacumCleaners.SelectedItem);

            }
        }

        private void savebtn_Click(object sender, RoutedEventArgs e)
        {
            _vacumeCleaner.Name = txtName.Text;
            _vacumeCleaner .Type = comboBox1.SelectedItem.ToString();
            _vacumeCleaner.Price =sliderSum.Value;

            vacumCleaners.Items.Refresh();
        }
    }
}
