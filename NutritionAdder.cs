using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.Common;
using System.Diagnostics.Eventing.Reader;
using System.Drawing.Imaging;
using System.Numerics;
using System.Windows.Forms;
using System.Xml.Linq;
using static FoodAdder.NutritionAdder;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace FoodAdder
{
    public partial class NutritionAdder : Form
    {
        bool FirstWrite = true;
        bool hasSaved = true;

        List<string> nutrients = new List<string>();
        Dictionary<string, string> TranslationDictionary = new();

        public NutritionAdder()
        {
            InitializeComponent();
            FoodTable.AutoGenerateColumns = true;
            AddValue.Enabled = false;
            IdTx.Enabled = false;
            nutrientTable.Enabled = false;
            DeleteEntry.Enabled = false;
        }

        void keyDownHandler(object sender, KeyEventArgs e)
        {
            if ((e.Control && e.KeyCode == Keys.S) || e.KeyCode == Keys.Enter)
            {
                int find = selectBox.FindString(selectBox.Text);
                if (find != -1) {
                    FoodTable.FirstDisplayedScrollingRowIndex = find;
                    FoodTable.Rows[find].Selected = true;
                }
                if (saveChanges.Enabled)
                {
                    SaveChanges(sender, e);
                }
                e.Handled = e.SuppressKeyPress = true;
            }
        }

        void updateFromCell(object sender, DataGridViewCellEventArgs e)
        {
            int r = e.RowIndex;
            int c = e.ColumnIndex;

            string id = (FoodTable[0, r].Value.ToString());
            foodItem item = foodDictionary[id];
            selectBox.SelectedItem = item;

            float newval = 0;

            if (c >= 2)
            {
                item.nutrients[nutrients[c - 2]] = float.TryParse(FoodTable[c, r].EditedFormattedValue.ToString(), out newval) ? newval : 0;
            }
            this.BeginInvoke(new MethodInvoker(() => { SaveChanges(sender, e); }));
            this.BeginInvoke(new MethodInvoker(() => { FoodTable.Rows[rowIndex - 1].Selected = true; FoodTable.FirstDisplayedScrollingRowIndex = rowIndex; }));
        }

        int rowIndex = 0;

        float ExtractNutrientValue(string json, string nutrient)
        {
            int nutrientIndex = json.IndexOf(nutrient);
            if (nutrientIndex != -1)
            {
                int valueStartIndex = json.IndexOf(':', nutrientIndex) + 1;
                int valueEndIndex = json.IndexOf(',', valueStartIndex);
                if (valueEndIndex == -1)
                {
                    valueEndIndex = json.IndexOf('}', valueStartIndex);
                }
                string valueString = json.Substring(valueStartIndex, valueEndIndex - valueStartIndex).Trim();
                valueString = valueString.Substring(valueString.IndexOf(':') + 1); // Remove quotes if present
                if (float.TryParse(valueString, out float value))
                {
                    return value;
                }
            }
            return 0f;
        }

        foodItem CreateFoodItem(string id, string scaleJson)
        {
            //After values, the format is "itemid": { "scales": { "nutritional:<nutrient>" : <value>, "nutritional:<nutrient>":<value>, ... } }
            int idindex = scaleJson.IndexOf(id);
            int firstBracketIndex = scaleJson.IndexOf('{', idindex);
            int closeBracketIndex = scaleJson.IndexOf('}', firstBracketIndex);
            if (scaleJson.Substring(firstBracketIndex, closeBracketIndex - firstBracketIndex).Contains("neoforge:conditions"))
            {
                firstBracketIndex = scaleJson.IndexOf('{', closeBracketIndex);
            }
            int valuesIndex = scaleJson.IndexOf('{', firstBracketIndex);
            string valuesSubstring = scaleJson.Substring(valuesIndex, scaleJson.IndexOf('}', valuesIndex) - valuesIndex + 1);
            foodItem fooditem = new foodItem();
            fooditem.nutrients = new Dictionary<string, float>();

            if (valuesIndex != -1)
            {
                // Extract the nutrient values from the JSON
                foreach (var kp in nutrients)
                {
                    if (fooditem.nutrients.ContainsKey(kp)) continue;
                    fooditem.nutrients.Add(kp, valuesSubstring.Contains(kp) ? ExtractNutrientValue(valuesSubstring, kp) : 0);
                }
            }
            fooditem.id = id;
            fooditem.name = id.Substring(id.IndexOf(':') + 1).Trim(' ', '\"').Replace('_', ' ');

            return fooditem;
        }

        Dictionary<string, foodItem> foodDictionary = new Dictionary<string, foodItem>();

        void browsePath_Click(object sender, EventArgs e)
        {

            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
            folderBrowserDialog.Description = "Select your kubeJs folder";
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                filePath.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void SelectBox_TextChanged(object sender, EventArgs e)
        {
            if (nutrientTable.GetControlFromPosition(0, 0) == null) return;
            hasSaved = false;
            bool isfull = false;
            for (int i = 0; i < nutrientTable.RowCount; i++)
            {
                if (nutrientTable.GetControlFromPosition(1, i).Text == string.Empty) { 
                    isfull = false;
                    break;
                }
            }

            if (!isfull && !foodDictionary.ContainsKey(selectBox.Text))
            {
                AddValue.Enabled = true;
            }
            else
            {
                AddValue.Enabled = false;
            }
        }

        private void SelectBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (nutrientTable.GetControlFromPosition(0, 0) == null) return;
            hasSaved = false;
            if (selectBox.SelectedItem == null) return;
            foodItem item = foodDictionary[((foodItem)selectBox.SelectedItem).id];
            IdTx.Text = item.id;

            for (int i = 0; i < nutrientTable.RowCount; i++)
            {
                nutrientTable.GetControlFromPosition(1, i).Text = item.nutrients[nutrientTable.GetControlFromPosition(0, i).Text].ToString();
            }
            if (selectBox.SelectedIndex < FoodTable.RowCount)
            if (FoodTable.Rows[selectBox.SelectedIndex] != null)
            {
                FoodTable.Rows[selectBox.SelectedIndex].Selected = true;
                FoodTable.FirstDisplayedScrollingRowIndex = selectBox.SelectedIndex;
            }
        }

        private void AddValue_Click(object sender, EventArgs e)
        {
            hasSaved = false;
            if (foodDictionary.ContainsKey(IdTx.Text))
            {
                MessageBox.Show("Food item with this ID already exists.");
                return;
            }
            bool allinit = true;

            for (int i = 0; i < nutrientTable.RowCount; i++)
            {
                if (nutrientTable.GetControlFromPosition(1, i).Text == string.Empty)
                {
                    allinit = false;
                    break;
                }
            }

            if (allinit)
            {
                foodItem newItem = new foodItem();
                newItem.nutrients = new Dictionary<string, float>();
                newItem.id = IdTx.Text;
                newItem.name = selectBox.Text;
                //Read all rows, assume that row index is equal to string index since that's the order we add the rows in, then parse the value there and set that nutrient to it
                for (int i = 0; i < nutrientTable.RowCount; i++)
                {
                    if (float.TryParse(nutrientTable.GetControlFromPosition(1, i).Text, out float val)) newItem.nutrients[nutrients[i]] = val;
                }

                selectBox.SelectedItem = newItem;
                rowIndex = FoodTable.RowCount;
                foodDictionary.TryAdd(newItem.id, newItem);
                overwriteOldFiles(foodDictionary, filePath.Text);
            }
        }

        private void SaveChanges(object sender, EventArgs e)
        {
            if (selectBox.SelectedItem == null) return;
            if (((foodItem)selectBox.SelectedItem).id != FoodTable.SelectedRows[0].Cells[0].Value.ToString()) return;

            foodItem newFood = new foodItem();
            newFood.nutrients = new Dictionary<string, float>();

            newFood.id = ((foodItem)selectBox.SelectedItem).id;
            newFood.name = ((foodItem)selectBox.SelectedItem).name;

            for (int i = 0; i < nutrientTable.RowCount; i++)
            {
                if (float.TryParse(nutrientTable.GetControlFromPosition(1, i).Text, out float val)) newFood.nutrients[nutrients[i]] = float.Round(val, 3);
            }

            foodDictionary[((foodItem)selectBox.SelectedItem).id] = newFood;

            overwriteOldFiles(foodDictionary, filePath.Text);
        }

        private void overwriteOldFiles(Dictionary<string, foodItem> foodDictionary, string path)
        {
            int index = rowIndex;
            string scalePath = string.Concat(path, "\\data\\nutritional\\data_maps\\item\\nutrient_scales.json");
            string mainPath = string.Concat(path, "\\server_scripts\\main.js");
            string scaleJson, mainJs;
            string scaleJsonOld = string.Empty, mainJsOld;
            string nonNutrientPartMain;

            if (File.Exists(scalePath) && File.Exists(mainPath))
            {
                mainJs = File.ReadAllText(mainPath);
                mainJsOld = mainJs;
                scaleJsonOld = File.ReadAllText(scalePath);

                //Save everything we're not touching
                nonNutrientPartMain = mainJs.Substring(mainJs.IndexOf("})", mainJs.IndexOf("event.add('nutritional:nutrient")) + 2);
            }
            else
            {
                MessageBox.Show("One or both of the files do not exist.");
                return;
            }

            mainJs = "ServerEvents.tags('item', event => {";
            scaleJson = "{\n \"values\": {\n";

            foreach (var item in foodDictionary)
            {
                //Failsafe
                bool failsafe = true;
                foreach (var nutrient in item.Value.nutrients)
                {
                    if (nutrient.Value != 0)
                    {
                        failsafe = false;
                    }
                }

                foodItem food = item.Value;

                if (failsafe) {
                    string placeholder = "vegetable";
                    if (TranslationDictionary.ContainsValue("vegetable"))
                    {
                        foreach (var val in TranslationDictionary)
                        {
                            if (val.Value == "vegetable") placeholder = val.Key;
                        }
                    }
                    mainJs += "event.add('nutritional:nutrient/" + placeholder + "', '" + food.id + "')\n";

                    scaleJson += "\"" + item.Value.id + "\": {\n\"scales\": {" + "\"nutritional:" + placeholder + "\": " + 0;
                    continue;
                }
                else
                {
                    //If any nutrient value is above 0, it must be included in main.js
                    for (int i = 0; i < food.nutrients.Count; i++)
                    {
                        if (food.nutrients.ContainsKey(nutrients[i]))
                        {
                            string nutrient = nutrients[i];
                            if (TranslationDictionary.ContainsKey(nutrient)){
                                nutrient = TranslationDictionary[nutrient];
                            }
                            if (food.nutrients[nutrients[i]] == 0) continue;
                            mainJs += "event.add('nutritional:nutrient/" + nutrient + "', '" + food.id + "')\n";
                        }
                    }

                    //Map scales
                    scaleJson += "\"" + food.id + "\": {\n \"scales\": {\n";
                    for (int i = 0; i < nutrients.Count; i++)
                    {
                        if (food.nutrients.ContainsKey(nutrients[i]))
                        {
                            string nutrient = nutrients[i];
                            if (TranslationDictionary.ContainsKey(nutrient))
                            {
                                nutrient = TranslationDictionary[nutrient];
                            }
                            if (food.nutrients[nutrients[i]] == 0) continue;
                            scaleJson += "\"nutritional:" + nutrient + "\": " + food.nutrients[nutrients[i]] + ",";
                        }
                    }
                }

                if (scaleJson[scaleJson.Length - 1] == ',') scaleJson = scaleJson.Substring(0, scaleJson.Length - 1);
                scaleJson += "}\n},\n";
            }
            mainJs += "})";
            scaleJson = scaleJson.Substring(0, scaleJson.Length - 1);
            scaleJson = scaleJson.Substring(0, scaleJson.Length - 1);
            scaleJson += "}\n}";
            File.WriteAllText(scalePath, scaleJson);
            File.WriteAllText(mainPath, string.Concat(mainJs, nonNutrientPartMain));

            if (FirstWrite) {
                File.WriteAllText(scalePath + ".old", scaleJsonOld);
                File.WriteAllText(mainPath + ".old", mainJsOld);
                FirstWrite = false;
            }


            DataTable savior = new DataTable();

            savior.Columns.Add("id");
            savior.Columns.Add("name");

            for (int i = 0; i < nutrients.Count; i++)
            {
                savior.Columns.Add(nutrients[i]);
            }
            foreach (var food in foodDictionary)
            {
                string[] nutrientparams = new string[nutrients.Count + 2];
                nutrientparams[0] = food.Key;
                nutrientparams[1] = food.Value.name;
                for (int i = 2; i < nutrients.Count + 2; i++)
                {
                    nutrientparams[i] = ((food.Value.nutrients.TryGetValue(nutrients[i - 2], out float val) == true) ? val : 0).ToString();
                }
                savior.Rows.Add(nutrientparams);
            }
            FoodTable.DataSource = savior;
            FoodTable.Columns[0].ReadOnly = FoodTable.Columns[1].ReadOnly = true;

            FoodTable.Rows[index].Selected = true;
            FoodTable.FirstDisplayedScrollingRowIndex = index;

            hasSaved = true;
        }

        private void DiscardChanges_Click(object sender, EventArgs e)
        {
            foodItem oldItem = foodDictionary[((foodItem)selectBox.SelectedItem).id];

            for (int i = 0; i < nutrientTable.RowCount; i++)
            {
                nutrientTable.GetControlFromPosition(1, i).Text = oldItem.nutrients[nutrients[i]].ToString();
            }
        }

        private void FoodTable_SelectionChanged(object sender, EventArgs e)
        {
            if (nutrientTable.GetControlFromPosition(0, 0) == null) return;
            hasSaved = false;
            if (FoodTable.SelectedRows.Count == 0) return;
            else if (FoodTable.SelectedRows[0].Cells.Count == 0) return;

            selectBox.SelectedItem = foodDictionary[FoodTable.SelectedRows[0].Cells[0].Value.ToString()];

            if (FoodTable.SelectedRows.Count > 0)
            {
                DeleteEntry.Enabled = true;
                rowIndex = FoodTable.SelectedRows[0].Index;
            }

            if (FoodTable.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = FoodTable.SelectedRows[0];
                string selectedId = selectedRow.Cells["id"].Value.ToString();
                foodItem selectedItem = foodDictionary[selectedId];
                IdTx.Text = selectedItem.id;

                for (int i = 0; i < nutrientTable.RowCount; i++)
                {
                    if (nutrientTable.GetControlFromPosition(1, i) == null) throw new NullReferenceException();
                    nutrientTable.GetControlFromPosition(1, i).Text = selectedItem.nutrients[nutrients[i]].ToString();
                }
                selectBox.Text = selectedItem.name;
            }
        }

        private void SumCheck_CheckedChanged(object sender, EventArgs e)
        {
            hasSaved = false;
            
        }

        private void DeleteEntry_Click(object sender, EventArgs e)
        {
            string id = string.Empty;
            if (FoodTable.Rows.Count > 0)
            {
                id = FoodTable.SelectedRows[0].Cells[0].Value.ToString();
            }
            else return;

            foodDictionary.Remove(id);
            rowIndex = foodDictionary.Count - 1;
            overwriteOldFiles(foodDictionary, filePath.Text);
        }

        private void filePath_TextChanged(object sender, EventArgs e)
        {
            string selectedpath = filePath.Text;
            string scalePath = string.Concat(selectedpath, "\\data\\nutritional\\data_maps\\item\\nutrient_scales.json");
            string mainPath = string.Concat(selectedpath, "\\server_scripts\\main.js");
            string nutrPath = string.Concat(selectedpath, "\\data\\nutritional\\nutritional\\nutrient\\");
            string usLangPath = string.Concat(selectedpath, "\\assets\\nutritional\\lang\\en_us.json");

            List<string> banList = new List<string>();
            banList.Add("grain");
            banList.Add("protein");
            banList.Add("dairy");
            banList.Add("fruit");
            banList.Add("vegetable");

            string lang = string.Empty;

            nutrientTable.ColumnCount = 2;

            if (File.Exists(usLangPath)) lang = File.ReadAllText(usLangPath);
            if (!Directory.Exists(nutrPath)) return;

            TextBox ctrl;

            foreach (var file in Directory.GetFiles(nutrPath))
            {

                if (file.Substring(file.Length - 5).Equals(".json"))
                {
                    int suffixIndex = file.IndexOf(".json");
                    int nameStart = file.LastIndexOf("\\") + 1;
                    string nutrientName = file.Substring(nameStart, suffixIndex - nameStart);
                    string realname = nutrientName;
                    int nutrientTranslationIndex = lang.IndexOf(':', lang.IndexOf(nutrientName)) + 1;
                    int endIndex = lang.IndexOf(',', nutrientTranslationIndex);
                    if (endIndex == -1) endIndex = lang.IndexOf('}', nutrientTranslationIndex);
                    if (lang.Contains(nutrientName)) nutrientName = lang.Substring(nutrientTranslationIndex, endIndex - nutrientTranslationIndex);
                    nutrientName = nutrientName.ToLower().Trim();
                    foreach (var banned in banList)
                    {
                        if (realname.Contains(banned))
                        {
                            TranslationDictionary.TryAdd(nutrientName, banned);
                        }
                    }
                    nutrients.Add(nutrientName);
                    nutrientTable.RowCount++;
                    nutrientTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    for (int col = 0; col < nutrientTable.ColumnCount; col++)
                    {
                        if (col == 0) ctrl = new TextBox { Text = nutrientName, Dock = DockStyle.Fill, ReadOnly = true };
                        else ctrl = new TextBox { Text = " ", Dock = DockStyle.Fill };
                        ctrl.Margin = new Padding(0);
                        nutrientTable.Controls.Add(ctrl, col, nutrientTable.RowCount - 1);
                    }
                }
            }


            foreach (var banned in banList)
            {
                if (TranslationDictionary.ContainsValue(banned)) continue;

                nutrients.Add(banned);

                nutrientTable.RowCount++;
                nutrientTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                ctrl = new TextBox { Text = banned, Dock = DockStyle.Fill, ReadOnly = true };
                ctrl.Margin = new Padding(0);
                nutrientTable.Controls.Add(ctrl, 0, nutrientTable.RowCount - 1);
                ctrl = new TextBox { Text = " ", Dock = DockStyle.Fill };
                ctrl.Margin = new Padding(0);
                nutrientTable.Controls.Add(ctrl, 1, nutrientTable.RowCount - 1);
            }

            if (File.Exists(scalePath)
                && File.Exists(mainPath))
            {
                IdTx.Enabled = true;
                nutrientTable.Enabled = true;


                string scaleJson = File.ReadAllText(scalePath);
                string mainJs = File.ReadAllText(mainPath);

                if (!mainJs.Contains("ServerEvents.tags('item', event => "))
                {
                    File.AppendAllText(mainPath, "\n\nServerEvents.tags('item', event => {\n    // Add your item tags here\n});");
                }
                int readIndex = mainJs.IndexOf("ServerEvents.tags('item', event => ");
                while (mainJs.Substring(readIndex, 2) != "})")
                {
                    if (mainJs[readIndex] == 'e')
                    {
                        string substring = mainJs.Substring(readIndex, 31);
                        //if (substring.Contains("event.add('nutritional:nutrient"))
                        if (string.Equals(substring, "event.add('nutritional:nutrient"))
                        {
                            int idStartIndex = mainJs.IndexOf('\'', mainJs.IndexOf(',', readIndex)) + 1;
                            int idEndIndex = mainJs.IndexOf('\'', idStartIndex);
                            string id = mainJs.Substring(idStartIndex, idEndIndex - idStartIndex);
                            foodItem item = CreateFoodItem(id, scaleJson);
                            if (!foodDictionary.ContainsKey(id))
                            {
                                foodDictionary.TryAdd(id, item);
                            }
                        }
                    }
                    readIndex++;
                }
                saveChanges.Enabled = true;
                DiscardChanges.Enabled = true;
                AddValue.Enabled = true;
                selectBox.DisplayMember = "name";
                var foodList = foodDictionary.Values.ToList();
                
                selectBox.DataSource = new BindingList<foodItem>(foodList);

                DataTable savior = new DataTable();

                savior.Columns.Add("id");
                savior.Columns.Add("name");

                for (int i = 0; i < nutrients.Count; i++)
                {
                    if (!savior.Columns.Contains(nutrients[i])) savior.Columns.Add(nutrients[i]);
                }
                foreach (var food in foodDictionary)
                {
                    string[] nutrientparams = new string[nutrients.Count + 2];
                    nutrientparams[0] = food.Key;
                    nutrientparams[1] = food.Value.name;
                    for (int i = 2; i < nutrients.Count + 2; i++)
                    {
                        nutrientparams[i] = ((food.Value.nutrients.TryGetValue(nutrients[i - 2], out float val) == true) ? val : 0).ToString();
                    }
                    savior.Rows.Add(nutrientparams);
                }
                FoodTable.DataSource = savior;
                FoodTable.Columns[0].ReadOnly = FoodTable.Columns[1].ReadOnly = true;
            }
            else
            {
                FoodTable.DataSource = null;
            }
        }

        private void Import_Click(object sender, EventArgs e)
        {
            OpenFileDialog fileBrowserDialog = new OpenFileDialog();
            fileBrowserDialog.Filter = "Log files (*.log)|*.log";


            if (fileBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                string contents = File.ReadAllText(fileBrowserDialog.FileName);
                string indicator = "---items tagged c:foods---";

                if (!contents.Contains(indicator))
                {
                    MessageBox.Show("Make sure your logging method marks the line preceding the id dump with \"---items tagged c:foods---\"");
                    return;
                }
                int startindex = contents.IndexOf(indicator) + indicator.Length;
                //This is because it's logged multiple times for some reason? Check it until we're at the last one
                while (contents.IndexOf(indicator, startindex) != -1) startindex = contents.IndexOf(indicator, startindex) + indicator.Length;

                int endindex = 0;
                string id = string.Empty;
                int absoluteEnd = contents.IndexOf("[minecraft:item]");

                do
                {
                    startindex = contents.IndexOf("[INFO]", startindex) + 6;
                    endindex = contents.IndexOf("[", startindex);
                    id = contents.Substring(startindex, endindex - startindex);
                    foodItem toBeAdded = new foodItem();
                    toBeAdded.nutrients = new Dictionary<string, float>();
                    toBeAdded.id = id.Trim();
                    toBeAdded.name = id.Substring(id.IndexOf(':') + 1).Replace("_", " ").Trim();

                    for (int i = 0; i < nutrients.Count; i++)
                    {
                        toBeAdded.nutrients[nutrients[i]] = 0;
                    }

                    foodDictionary.TryAdd(id.Trim(), toBeAdded);
                }
                while (!contents.Substring(endindex, 50).Contains("[minecraft:item]"));
            }
        }
        private void NutritionAdder_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (hasSaved) return;
            if (MessageBox.Show("You have unsaved changes\nAre you sure you want to exit?", "", MessageBoxButtons.YesNo) == DialogResult.No)
                e.Cancel = true;
        }

        public class foodItem
        {
            public string id { get; set; }
            public string name { get; set; }

            public Dictionary<string, float> nutrients { get; set; }

            public static int Compare(foodItem a, foodItem b)
            {
                return string.Compare(a.name, b.name);
            }
        }

        public class foodComparer : IComparer<foodItem>
        {
            public int Compare(foodItem? x, foodItem? y)
            {
                return foodItem.Compare(x, y);
            }
        }

    }
}
