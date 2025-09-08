using System.Data;
using System.Text;
using System.Windows.Forms;

namespace Prog2_1
{
    public partial class Form1 : Form
    {
        public void TableLoad() //Ide másoljuk a betöltést
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Szöveges fájlok|*.txt"; // Csak txt fájlok kiválasztása

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // A fájl összes sorának beolvasása
                    string[] sorok = System.IO.File.ReadAllLines(dlg.FileName);
                    foreach (var sor in sorok)
                    {
                        // Feltételezett formátum: Név;Neptun;Szak;Telefon;Átlag;KépElérésiÚt
                        string[] mezok = sor.Split(';');
                        if (mezok.Length >= 6)
                        {
                            // Új Student példány létrehozása és feltöltése
                            Student hallgato = new Student()
                            {
                                Nev = mezok[0],
                                NeptunKod = mezok[1],
                                Szak = mezok[2],
                                Telefon = mezok[3],
                                Atlag = int.Parse(mezok[4]), // Átlag átalakítása int-re
                                KepEleresiUt = mezok[5]
                            };

                            // Hozzáadás a listához és a DataTable-höz
                            hallgatok.Add(hallgato);
                            dataTable.Rows.Add(hallgato.Nev, hallgato.NeptunKod, hallgato.Szak, hallgato.Telefon, hallgato.Atlag, hallgato.KepEleresiUt);
                        }
                    }
                    MessageBox.Show("Betöltés kész!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hiba a betöltés során: " + ex.Message);
                }
            }
        }   
        // A hallgatók listája, amely Student objektumokat tárol
        private List<Student> hallgatok = new List<Student>();
        // A megjelenítéshez használt DataTable (adatokat táblázatos formában tárolja)
        private DataTable dataTable = new DataTable();

        public Form1()
        {
            InitializeComponent(); // Alapértelmezett komponensek inicializálása
            InicializalKontrollokat(); // Saját metódus, amely elõkészíti az UI elemeket
        }

        /// <summary>
        /// A DataGridView-hez tartozó oszlopokat inicializálja a DataTable-ben
        /// </summary>
        private void InicializalKontrollokat()
        {
            dataTable.Columns.Add("Nev");
            dataTable.Columns.Add("NeptunKod");
            dataTable.Columns.Add("Szak");
            dataTable.Columns.Add("Telefon");
            dataTable.Columns.Add("Atlag", typeof(int)); // Az átlag numerikus típus
            dataTable.Columns.Add("KepEleresiUt");

            // A DataTable hozzárendelése a DataGridView-hez adatforrásként
            dataGridView1.DataSource = dataTable;
        }

        /// <summary>
        /// Adatok betöltése egy szöveges fájlból (button4_Click)
        /// </summary>
        private void button4_Click(object sender, EventArgs e) //Betöltés
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Szöveges fájlok|*.txt"; // Csak txt fájlok kiválasztása

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // A fájl összes sorának beolvasása
                    string[] sorok = System.IO.File.ReadAllLines(dlg.FileName);
                    foreach (var sor in sorok)
                    {
                        // Feltételezett formátum: Név;Neptun;Szak;Telefon;Átlag;KépElérésiÚt
                        string[] mezok = sor.Split(';');
                        if (mezok.Length >= 6)
                        {
                            // Új Student példány létrehozása és feltöltése
                            Student hallgato = new Student()
                            {
                                Nev = mezok[0],
                                NeptunKod = mezok[1],
                                Szak = mezok[2],
                                Telefon = mezok[3],
                                Atlag = int.Parse(mezok[4]), // Átlag átalakítása int-re
                                KepEleresiUt = mezok[5]
                            };

                            // Hozzáadás a listához és a DataTable-höz
                            hallgatok.Add(hallgato);
                            dataTable.Rows.Add(hallgato.Nev, hallgato.NeptunKod, hallgato.Szak, hallgato.Telefon, hallgato.Atlag, hallgato.KepEleresiUt);
                        }
                    }
                    MessageBox.Show("Betöltés kész!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hiba a betöltés során: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Kép kiválasztása és megjelenítése PictureBox-ban (button3_Click)
        /// </summary>
        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Képek|*.jpg;*.png;*.bmp"; // Csak képformátumok
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.ImageLocation = dlg.FileName; // Kiválasztott kép megjelenítése
            }
        }

        /// <summary>
        /// Új hallgató hozzáadása (button1_Click)
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            // Új hallgató létrehozása a felhasználó által megadott adatokkal
            var hallgato = new Student()
            {
                Nev = textBox1.Text,
                NeptunKod = textBox2.Text,
                Szak = comboBox1.Text,
                Telefon = maskedTextBox1.Text,
                Atlag = trackBar1.Value,
                KepEleresiUt = pictureBox1.ImageLocation
            };

            // Hozzáadás a listához és a DataTable-höz
            hallgatok.Add(hallgato);
            dataTable.Rows.Add(hallgato.Nev, hallgato.NeptunKod, hallgato.Szak, hallgato.Telefon, hallgato.Atlag, hallgato.KepEleresiUt);
            dataGridView1.DataSource = dataTable; // Frissítés

            // Debug célra: hány sora van a DataTable-nek
            // MessageBox.Show(dataTable.Rows.Count.ToString());
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Jelenleg üres, szükség esetén kezelheti a cellákra kattintást
        }

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {
            // BindingSource eseménykezelõ – jelenleg üres
        }

        /// <summary>
        /// TrackBar értékének megjelenítése és a háttérszín változtatása (trackBar1_Scroll)
        /// </summary>
        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            int ertek = trackBar1.Value;
            labelAtlag.Text = ertek.ToString(); // Label frissítése

            // Színkódolás az érték alapján
            if (ertek <= 2)
                pictureBox1.BackColor = Color.Red;
            else if (ertek == 3)
                pictureBox1.BackColor = Color.Yellow;
            else
                pictureBox1.BackColor = Color.LightGreen;
        }

        /// <summary>
        /// Adatok mentése TXT fájlba (button2_Click)
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Szöveges fájl (*.txt)|*.txt";
            saveFileDialog.Title = "Adatok mentése TXT fájlba";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                {
                    foreach (DataRow row in dataTable.Rows)
                    {
                        // Sor összeállítása pontosvesszõvel elválasztott mezõkkel
                        string sor = string.Join(";", row.ItemArray);
                        writer.WriteLine(sor);
                    }
                }
                MessageBox.Show("Adatok sikeresen elmentve TXT fájlba!", "Mentés", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Kiválasztott sor törlése a DataGridView-bõl és a DataTable-bõl (button5_Click)
        /// </summary>
        private void button5_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                // Az aktuális sor lekérése DataRowView-ként
                DataRowView rowView = dataGridView1.CurrentRow.DataBoundItem as DataRowView;
                if (rowView != null)
                {
                    rowView.Row.Delete(); // Sor törlése a DataTable-bõl
                }
            }
            else
            {
                MessageBox.Show("Nincs kiválasztott sor a törléshez!", "Figyelem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void betöltésToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TableLoad();
        }
    }
}
