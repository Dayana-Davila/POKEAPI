using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using Newtonsoft.Json;

namespace API
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            string pokemon = txtPokemon.Text.ToLower();

            HttpClient client = new HttpClient();

            string url = $"https://pokeapi.co/api/v2/pokemon/{pokemon}";

            string json = await client.GetStringAsync(url);

            Pokemon p = JsonConvert.DeserializeObject<Pokemon>(json);

            lblNombre.Text = "Nombre: " + p.name;
            lblAltura.Text = "Altura: " + p.height;
            lblPeso.Text = "Peso: " + p.weight;

            // 🖼️ Cargar imagen
            pbPokemon.Load(p.sprites.front_default);

            client.Dispose();
        }
    }
}
