using MySql.Data.MySqlClient;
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

namespace CodecampWpf
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		private Statisztika statisztika = new Statisztika();
		public MainWindow()
		{
			InitializeComponent();
			ReloadCourses();
		}

		public void ReloadCourses()
		{
			if (!statisztika.LoadCourses())
			{
				MessageBox.Show("Adatbázis hiba, nem sikerült betölteni a képzéseket", "Adatbázis hiba", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}
			else
			{
				CoursesList.Items.Clear();
				foreach (var c in statisztika.Courses)
				{
					CoursesList.Items.Add(c);
				}
			}
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				var id = CoursesList.SelectedItem;
				if (id == null)
				{
					MessageBox.Show("Nincs kiválasztott kurzus", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
				else
				{
					var result = MessageBox.Show("Biztos, hogy kitörli az adott kurzust?", "Elfogad?", MessageBoxButton.YesNo, MessageBoxImage.Question);
					if (result == MessageBoxResult.Yes)
					{
						var conn = Db.Open();
						var cmd = new MySqlCommand("DELETE FROM records WHERE id = @id", conn);
						cmd.Parameters.AddWithValue("id", id);
						cmd.ExecuteNonQuery();
						ReloadCourses();
					}
				}
			}
			catch (Exception)
			{
				MessageBox.Show("Adatbázis hiba, nem sikerült törölni", "Adatbázis hiba", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
	}
}