using System.Windows.Forms;
using MongoDB.Bson;
using System.IO;

namespace PingvinApp
{
    public partial class Form1 : Form
    {
        private readonly PingvinService _service = new();
        private Pingvin? _vald;
        private ListBox listBoxPingviner = null!;
        private PictureBox pictureBox = null!;
        private string _valdBildBase64 = string.Empty;

        public Form1()
        {
            InitializeComponent();
            SkapaKontroller();
            UppdateraLista();
        }

        private void SkapaKontroller()
        {
            // --- Etiketter och textrutor ---
            var lblNamn = new Label { Text = "Namn:", Location = new(10, 10) };
            var txtNamn = new TextBox { Location = new(10, 30), Width = 200 };
            var lblVikt = new Label { Text = "Vikt:", Location = new(10, 60) };
            var txtVikt = new TextBox { Location = new(10, 80), Width = 200 };

            // --- Välj bild-knapp ---
            var btnValjBild = new Button { Text = "Välj bild", Location = new(10, 110), Width = 100 };
            btnValjBild.Click += (_, __) => ValjBild();

            // --- CRUD-knappar ---
            var btnLaggTill = new Button { Text = "Lägg till", Location = new(120, 110) };
            btnLaggTill.Click += async (_, __) => await LaggTill(txtNamn, txtVikt);

            var btnUppdatera = new Button { Text = "Uppdatera", Location = new(220, 110) };
            btnUppdatera.Click += async (_, __) => await Uppdatera(txtNamn, txtVikt);

            var btnRadera = new Button { Text = "Radera", Location = new(320, 110) };
            btnRadera.Click += async (_, __) => await Radera();

            // --- ListBox ---
            listBoxPingviner = new ListBox
            {
                Location = new(10, 150),
                Size = new(280, 150)
            };
            listBoxPingviner.SelectedIndexChanged += async (_, __) =>
            {
                _vald = listBoxPingviner.SelectedItem as Pingvin;
                VisaBild();
            };

            // --- PictureBox ---
            pictureBox = new PictureBox
            {
                Location = new(300, 150),
                Size = new(200, 200),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };

            // --- Lägg till alla kontroller ---
            Controls.AddRange(new Control[]
            {
                lblNamn, txtNamn, lblVikt, txtVikt,
                btnValjBild, btnLaggTill, btnUppdatera, btnRadera,
                listBoxPingviner, pictureBox
            });
        }

        private void ValjBild()
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Bilder|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                byte[] bytes = File.ReadAllBytes(ofd.FileName);
                _valdBildBase64 = Convert.ToBase64String(bytes);
                MessageBox.Show("Bild vald! Klicka 'Lägg till' för att spara.");
            }
        }

        private async Task LaggTill(TextBox n, TextBox v)
        {
            var p = new Pingvin
            {
                Namn = n.Text,
                Vikt = double.TryParse(v.Text, out double vv) ? vv : 0,
                BildBase64 = _valdBildBase64
            };

            // Standardbild om ingen vald
            if (string.IsNullOrEmpty(p.BildBase64))
            {
                p.BildBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==";
            }

            await _service.LaggTillAsync(p);
            _valdBildBase64 = string.Empty;
            UppdateraLista();
            n.Clear(); v.Clear();
        }

        private async Task Uppdatera(TextBox n, TextBox v)
        {
            if (_vald == null) return;
            _vald.Namn = n.Text;
            _vald.Vikt = double.TryParse(v.Text, out double vv) ? vv : _vald.Vikt;
            _vald.BildBase64 = _valdBildBase64; // Behåller vald bild (eller lägg till ny)
            await _service.UppdateraAsync(_vald);
            UppdateraLista();
        }

        private async Task Radera()
        {
            if (_vald == null) return;
            await _service.RaderaAsync(_vald.Id);
            UppdateraLista();
        }

        private async void UppdateraLista()
        {
            listBoxPingviner.DataSource = await _service.HamtaAllaAsync();
            pictureBox.Image = null;
        }

        private void VisaBild()
        {
            if (_vald == null || string.IsNullOrEmpty(_vald.BildBase64))
            {
                pictureBox.Image = null;
                return;
            }

            try
            {
                byte[] bytes = Convert.FromBase64String(_vald.BildBase64);
                using var ms = new MemoryStream(bytes);
                pictureBox.Image = Image.FromStream(ms);
            }
            catch
            {
                pictureBox.Image = null;
            }
        }
    }
}