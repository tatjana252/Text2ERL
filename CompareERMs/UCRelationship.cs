using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CompareERMs
{
    public partial class UCRelationship : UserControl
    {
        public UCRelationship(string entity1, string multiplicity1, string relationshipname, string multiplicity2, string entity2)
        {
            InitializeComponent();
            txtEntity1.Text = entity1;
            txtEntity2.Text = entity2;
            txtMultiplicity1.Text = multiplicity1;
            txtMultiplicity2.Text = multiplicity2;
            txtRelationshipName.Text = relationshipname;
            this.AutoScroll = true;
        }
    }
}
