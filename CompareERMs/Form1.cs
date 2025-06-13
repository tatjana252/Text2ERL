using CompareERMs.ViewModel;
using System.Text.Json;
using Text2ERL.Model;

namespace CompareERMs
{
    public partial class Form1 : Form
    {
        private string path = @"C:\Users\tanja\OneDrive - Fakultet organizacionih nauka\Radovi\EBT 2025\redosled_zahteva_json.json";
        private string path_result_no_heuristics = @"C:\Users\tanja\OneDrive - Fakultet organizacionih nauka\Radovi\EBT 2025\final_entities_no_heuristics.txt";
        private string paht_result_heuristics = @"C:\Users\tanja\OneDrive - Fakultet organizacionih nauka\Radovi\EBT 2025\final_entities_with_heuristics.txt";
        public Form1()
        {
            InitializeComponent();
            pnlRelH.AutoScroll = true;
            AdjustRowAutoSize(dgvSpecializationNoH);

            pnlRelNoH.AutoScroll = true;





        }
        private List<Request>? requests;
        private List<ERLModel>? models_no_heuristics;
        private List<ERLModel>? models_with_heuristics;
        private void Form1_Load(object sender, EventArgs e)
        {
            //path = ShowFileBrowser();
            string requests_txt = File.ReadAllText(path);
            requests = JsonSerializer.Deserialize<List<Request>>(requests_txt, new JsonSerializerOptions { AllowTrailingCommas = true, PropertyNameCaseInsensitive = true });

            var options = new JsonSerializerOptions { AllowTrailingCommas = true };
            options.Converters.Add(new CardinalityBoundConverter());
            options.Converters.Add(new PredefinedTypeConverter());


            models_with_heuristics = JsonSerializer.Deserialize<List<ERLModel>>(
                File.ReadAllText(paht_result_heuristics), options);

            models_no_heuristics = JsonSerializer.Deserialize<List<ERLModel>>(
                File.ReadAllText(path_result_no_heuristics), options);

            List<Request> descriptionsList = new List<Request>();
            descriptionsList.Add(requests[0]);
            descriptionsList.Add(requests[1]);
            descriptionsList.Add(requests[3]);
            descriptionsList.Add(requests[5]);
            descriptionsList.Add(requests[6]);
            descriptionsList.Add(requests[9]);
            descriptionsList.Add(requests[11]);
            descriptionsList.Add(requests[12]);
            descriptionsList.Add(requests[13]);
            descriptionsList.Add(requests[14]);
            descriptionsList.Add(requests[15]);
            descriptionsList.Add(requests[16]);
            descriptionsList.Add(requests[18]);
            descriptionsList.Add(requests[19]);
            int id = 0;
            foreach (var request in descriptionsList)
            {
                request.Id = id++;
            }

            lbRequirements.DataSource = descriptionsList;
        }

        //private string ShowFileBrowser()
        //{
        //    OpenFileDialog ofd = new OpenFileDialog();
        //    ofd.Title = "Choose requests file";
        //    ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        //    ofd.ShowDialog();
        //    return ofd.FileName;
        //}

        private void lbRequirements_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvEntitiesH.DataSource = null;
            dgvEntitiesNoH.DataSource = null;
            pnlRelH.Controls.Clear();
            pnlRelNoH.Controls.Clear();


            Request? r = lbRequirements.SelectedItem as Request;
            if (r is not null)
            {
                txtVerbalDescription.Text = r.Text;

                ERLModel model_no_heuristics = models_no_heuristics[r.Id];
                dgvEntitiesNoH.DataSource = model_no_heuristics.Entities.Select(e => new { e.Name, Attributes = string.Join(", ", e.Attributes.Select(a => a.Name)) }).OrderBy(e => e.Name).ToList();

                foreach (var relationship in model_no_heuristics.Relationships)
                {
                    UCRelationship ucRel = new UCRelationship(relationship?.Mapping1?.DomainEntity?.Name,
                        $"({relationship?.Mapping1?.LowerBound}, {relationship?.Mapping1?.UpperBound}),",
                        relationship?.Name,
                         $"({relationship?.Mapping2?.LowerBound}, {relationship?.Mapping2?.UpperBound}),", relationship?.Mapping2?.DomainEntity?.Name);
                    pnlRelNoH.Controls.Add(ucRel);
                }
                dgvSpecializationNoH.DataSource = model_no_heuristics.GeneralizationSpecializations
                    .Select(g => new { g.SuperEntity.Name, SubEntities = string.Join(", ", g.SubEntities.Select(m => m.Name)) })
                    .OrderBy(g => g.Name).ToList();


                ERLModel model_with_heuristics = models_with_heuristics[r.Id];
                dgvEntitiesH.DataSource = model_with_heuristics.Entities.Select(e => new { e.Name, Attributes = string.Join(", ", e.Attributes.Select(a => a.Name)) }).OrderBy(e => e.Name).ToList();
                foreach (var relationship in model_with_heuristics.Relationships)
                {
                    UCRelationship ucRel = new UCRelationship(relationship?.Mapping1?.DomainEntity?.Name,
                        $"({relationship?.Mapping1?.LowerBound}, {relationship?.Mapping1?.UpperBound}),",
                        relationship?.Name,
                         $"({relationship.Mapping2?.LowerBound}, {relationship.Mapping2?.UpperBound}),",
                        relationship?.Mapping2?.DomainEntity?.Name);
                    pnlRelH.Controls.Add(ucRel);
                }
                dgvSpecializationH.DataSource = model_with_heuristics.GeneralizationSpecializations
                 .Select(g => new { g.SuperEntity.Name, SubEntities = string.Join(", ", g.SubEntities.Select(m => m.Name)) })
                 .OrderBy(g => g.Name).ToList();

                foreach (RowStyle rowStyle in pnlRelH.RowStyles)
                {
                    rowStyle.SizeType = SizeType.AutoSize;
                }
                pnlRelNoH.PerformLayout(); // Refresh layout to apply changes

                foreach (RowStyle rowStyle in pnlRelNoH.RowStyles)
                {
                    rowStyle.SizeType = SizeType.AutoSize;
                }
                pnlRelNoH.PerformLayout(); // Refresh layout to apply changes



                this.Refresh();
            }
        }

        private void AdjustRowAutoSize(DataGridView dgv)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                row.Height = row.GetPreferredHeight(row.Index, DataGridViewAutoSizeRowMode.AllCellsExceptHeader, true);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmResenja resenja = new FrmResenja();
            resenja.ShowDialog();
        }
    }
}
