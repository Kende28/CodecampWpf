using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodecampWpf
{
	public class Db
	{
		private const string ConnStr = "Server=localhost;Port=3306;Database=codecamp;Uid=root;Pwd=;";

		public static MySqlConnection Open()
		{
			var conn = new MySqlConnection(ConnStr);
			conn.Open();
			return conn;
		}

	}
}
