using Connect_to_datebase.Model;
using Connect_to_datebase.Models;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Connect_to_datebase
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DbConstantApp _contect = new DbConstantApp();
        public MainWindow()
        {
            InitializeComponent();

            if(_contect.student != null)
            {
                foreach (var item in _contect.student)
                {
                    ListBox.Items.Add(item);
                }
            }
        }



        private void save_Click(object sender, RoutedEventArgs e)
        {
            students std = new students(username.Text);
            _contect.student.Add(std);
            ListBox.Items.Add(std);
            _contect.SaveChanges();

            if (!string.IsNullOrWhiteSpace(Competence1.Text) || int.Parse(grade1.Text) <= 100 || int.Parse(grade1.Text) >= 0)
            {
                MessageBox.Show("Please enter a valid grade between 0 and 100 for Competence 1");
                competences comp1 = new competences(Competence1.Text, int.Parse(grade1.Text));
                _contect.competence.Add(comp1);
                ListBox.Items.Add(comp1);
                _contect.SaveChanges();
            }

            else if (!string.IsNullOrWhiteSpace(Competence2.Text) || int.Parse(grade2.Text) <= 100 || int.Parse(grade2.Text) >= 0)
            {
                MessageBox.Show("Please enter a valid grade between 0 and 100 for Competence 2");
                competences comp2 = new competences(Competence2.Text, int.Parse(grade2.Text));
                _contect.competence.Add(comp2);
                ListBox.Items.Add(comp2);
                _contect.SaveChanges();
            }

            else if (!string.IsNullOrWhiteSpace(Competence3.Text) || int.Parse(grade3.Text) <= 100 || int.Parse(grade3.Text) >= 0)
            {
                MessageBox.Show("Please enter a valid grade between 0 and 100 for Competence 3");
                competences comp3 = new competences(Competence3.Text, int.Parse(grade3.Text));
                _contect.competence.Add(comp3);
                ListBox.Items.Add(comp3);
                _contect.SaveChanges();
            }

            int g1 = int.Parse(grade1.Text);
            int g2 = int.Parse(grade2.Text);
            int g3 = int.Parse(grade3.Text);

            double total = (g1 + g2 + g3) / 3;

            MessageBox.Show($"The Total grade is : {total}");
        }

        private void delete_Click(object sender, RoutedEventArgs e)
                {
                    username.Text = "";
                    Competence1.Text = "";
                    Competence2.Text = "";
                    Competence3.Text = "";

                    grade1.Text = "";
                    grade2.Text = "";
                    grade3.Text = "";
                }
    }
}