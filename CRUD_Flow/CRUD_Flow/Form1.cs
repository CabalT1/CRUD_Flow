using System;
using System.Collections.Generic;
using System.Windows.Forms;

using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CRUD_Flow
{
    public partial class Form1 : Form
    {
        private List<Note> notes = new List<Note>();

        public Form1()
        {
            InitializeComponent();
            LoadNotes();
        }

        private void LoadNotes()
        {
            notes = FileManager.LoadNotes();
            RefreshList();
            if (notes.Count > 0)
                listBoxNotes.SelectedIndex = 0;
        }

        private void RefreshList()
        {
            listBoxNotes.Items.Clear();
            foreach (var note in notes)
            {
                listBoxNotes.Items.Add(note.Preview);
            }
        }


        private void listBoxNotes_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = listBoxNotes.SelectedIndex;
            if (index >= 0)
            {
                txtTitle.Text = notes[index].Title;
                richTextBox1.Text = notes[index].Content;
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(richTextBox1.Text))
            {
                MessageBox.Show("Please enter both a title and a note.");
                return;
            }

            var newNote = new Note
            {
                Title = txtTitle.Text.Trim(),
                Content = richTextBox1.Text,
                Date = DateTime.Now.Date 
            };

            notes.Add(newNote);
            FileManager.SaveNotes(notes);
            RefreshList();
            listBoxNotes.SelectedIndex = notes.Count - 1;

            txtTitle.Clear();
            richTextBox1.Clear();

        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            int index = listBoxNotes.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Please select a note to read.");
                return;
            }

            txtTitle.Text = notes[index].Title;
            richTextBox1.Text = notes[index].Content;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int index = listBoxNotes.SelectedIndex;
            if (index == -1) { MessageBox.Show("Please select a note to update."); return; }

            notes[index].Title = txtTitle.Text.Trim();
            notes[index].Content = richTextBox1.Text;
            notes[index].Date = DateTime.Now.Date; 
            FileManager.SaveNotes(notes);
            RefreshList();
            listBoxNotes.SelectedIndex = index;

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int index = listBoxNotes.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Select a note to delete.");
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this note?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                notes.RemoveAt(index);
                FileManager.SaveNotes(notes);
                RefreshList();
                if (notes.Count > 0)
                    listBoxNotes.SelectedIndex = 0;
                else
                {
                    txtTitle.Clear();
                    richTextBox1.Clear();
                }
            }

        }
    }
}