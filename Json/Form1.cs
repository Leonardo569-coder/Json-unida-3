namespace Json
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        // --- JSON processing helpers and UI handlers ---
        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                var text = File.ReadAllText(openFileDialog1.FileName);
                txtJson.Text = text;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog1.FileName, txtJson.Text);
            }
        }

        private void btnPretty_Click(object sender, EventArgs e)
        {
            try
            {
                var node = System.Text.Json.Nodes.JsonNode.Parse(txtJson.Text);
                txtJson.Text = node.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error pretty printing: " + ex.Message);
            }
        }

        private void btnMinify_Click(object sender, EventArgs e)
        {
            try
            {
                var node = System.Text.Json.Nodes.JsonNode.Parse(txtJson.Text);
                txtJson.Text = node.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = false });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error minifying: " + ex.Message);
            }
        }

        private void btnValidate_Click(object sender, EventArgs e)
        {
            try
            {
                System.Text.Json.Nodes.JsonNode.Parse(txtJson.Text);
                MessageBox.Show("JSON is valid.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid JSON: " + ex.Message);
            }
        }

        private void btnGetValue_Click(object sender, EventArgs e)
        {
            try
            {
                var root = System.Text.Json.Nodes.JsonNode.Parse(txtJson.Text);
                var node = GetValueAtPath(root, txtPath.Text);
                txtValue.Text = node == null ? "(null)" : node.ToJsonString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Get value error: " + ex.Message);
            }
        }

        private void btnSetValue_Click(object sender, EventArgs e)
        {
            try
            {
                var root = System.Text.Json.Nodes.JsonNode.Parse(txtJson.Text) ?? new System.Text.Json.Nodes.JsonObject();
                SetValueAtPath(root, txtPath.Text, System.Text.Json.Nodes.JsonNode.Parse(txtValue.Text));
                txtJson.Text = root.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Set value error: " + ex.Message);
            }
        }

        private void btnAddProperty_Click(object sender, EventArgs e)
        {
            // alias to SetValue
            btnSetValue_Click(sender, e);
        }

        private void btnRemoveProperty_Click(object sender, EventArgs e)
        {
            try
            {
                var root = System.Text.Json.Nodes.JsonNode.Parse(txtJson.Text);
                if (RemoveAtPath(root, txtPath.Text))
                {
                    txtJson.Text = root.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                }
                else MessageBox.Show("Path not found or could not remove.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Remove error: " + ex.Message);
            }
        }

        private void btnToClass_Click(object sender, EventArgs e)
        {
            try
            {
                var person = System.Text.Json.JsonSerializer.Deserialize<ExamplePerson>(txtJson.Text);
                if (person == null) MessageBox.Show("Deserialized to null");
                else MessageBox.Show($"Name: {person.Name}\nAge: {person.Age}\nEmail: {person.Email}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Deserialize error: " + ex.Message);
            }
        }

        private void btnFromClass_Click(object sender, EventArgs e)
        {
            var example = new ExamplePerson { Name = "Alice", Age = 30, Email = "alice@example.com" };
            txtJson.Text = System.Text.Json.JsonSerializer.Serialize(example, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
        }

        private void btnMerge_Click(object sender, EventArgs e)
        {
            try
            {
                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                var root = System.Text.Json.Nodes.JsonNode.Parse(txtJson.Text);
                var other = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(openFileDialog1.FileName));
                MergeNodes(root, other);
                txtJson.Text = root.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Merge error: " + ex.Message);
            }
        }

        private void btnExtractKeys_Click(object sender, EventArgs e)
        {
            try
            {
                var root = System.Text.Json.Nodes.JsonNode.Parse(txtJson.Text);
                var keys = new List<string>();
                CollectPaths(root, "", keys);
                txtJson.Text = string.Join(Environment.NewLine, keys);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Extract keys error: " + ex.Message);
            }
        }

        // --- Utility implementations ---
        private System.Text.Json.Nodes.JsonNode GetValueAtPath(System.Text.Json.Nodes.JsonNode root, string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return root;
            var parts = path.Split('.', StringSplitOptions.RemoveEmptyEntries);
            System.Text.Json.Nodes.JsonNode current = root;
            foreach (var p in parts)
            {
                if (current == null) return null;
                if (p.Contains("["))
                {
                    var name = p.Substring(0, p.IndexOf('['));
                    var idxStr = p.Substring(p.IndexOf('[')).Trim();
                    if (current is System.Text.Json.Nodes.JsonObject obj)
                    {
                        current = obj[name];
                    }
                    else return null;
                    // parse indices like [0]
                    var idxs = System.Text.RegularExpressions.Regex.Matches(idxStr, "\\[(\\d+)\\]");
                    foreach (System.Text.RegularExpressions.Match m in idxs)
                    {
                        if (current is System.Text.Json.Nodes.JsonArray arr)
                        {
                            if (int.TryParse(m.Groups[1].Value, out int idx) && idx >= 0 && idx < arr.Count)
                                current = arr[idx];
                            else return null;
                        }
                        else return null;
                    }
                }
                else
                {
                    if (current is System.Text.Json.Nodes.JsonObject obj)
                    {
                        current = obj[p];
                    }
                    else return null;
                }
            }
            return current;
        }

        private void SetValueAtPath(System.Text.Json.Nodes.JsonNode root, string path, System.Text.Json.Nodes.JsonNode value)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Path required");
            var parts = path.Split('.', StringSplitOptions.RemoveEmptyEntries);
            System.Text.Json.Nodes.JsonNode current = root;
            for (int i = 0; i < parts.Length - 1; i++)
            {
                var p = parts[i];
                if (p.Contains("["))
                {
                    var name = p.Substring(0, p.IndexOf('['));
                    var idxMatch = System.Text.RegularExpressions.Regex.Match(p, "\\[(\\d+)\\]");
                    int idx = idxMatch.Success ? int.Parse(idxMatch.Groups[1].Value) : -1;
                    if (current is System.Text.Json.Nodes.JsonObject obj)
                    {
                        if (obj[name] == null)
                        {
                            // create array if index present, else object
                            if (idx >= 0) obj[name] = new System.Text.Json.Nodes.JsonArray(); else obj[name] = new System.Text.Json.Nodes.JsonObject();
                        }
                        current = obj[name];
                        if (idx >= 0)
                        {
                            var arr = current as System.Text.Json.Nodes.JsonArray;
                            while (arr.Count <= idx) arr.Add(null);
                            current = arr[idx] ?? (arr[idx] = new System.Text.Json.Nodes.JsonObject());
                        }
                    }
                    else throw new InvalidOperationException("Expected object while traversing path");
                }
                else
                {
                    if (current is System.Text.Json.Nodes.JsonObject obj)
                    {
                        if (obj[parts[i]] == null) obj[parts[i]] = new System.Text.Json.Nodes.JsonObject();
                        current = obj[parts[i]];
                    }
                    else throw new InvalidOperationException("Expected object while traversing path");
                }
            }
            // last segment
            var last = parts[parts.Length - 1];
            if (last.Contains("["))
            {
                var name = last.Substring(0, last.IndexOf('['));
                var idxMatch = System.Text.RegularExpressions.Regex.Match(last, "\\[(\\d+)\\]");
                int idx = idxMatch.Success ? int.Parse(idxMatch.Groups[1].Value) : -1;
                if (current is System.Text.Json.Nodes.JsonObject obj)
                {
                    if (obj[name] == null) obj[name] = new System.Text.Json.Nodes.JsonArray();
                    var arr = obj[name] as System.Text.Json.Nodes.JsonArray;
                    if (idx < 0) throw new ArgumentException("Index required for array segment");
                    while (arr.Count <= idx) arr.Add(null);
                    arr[idx] = value;
                }
                else throw new InvalidOperationException("Expected object to set array element");
            }
            else
            {
                if (current is System.Text.Json.Nodes.JsonObject obj)
                {
                    obj[last] = value;
                }
                else throw new InvalidOperationException("Expected object to set property");
            }
        }

        private bool RemoveAtPath(System.Text.Json.Nodes.JsonNode root, string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return false;
            var parts = path.Split('.', StringSplitOptions.RemoveEmptyEntries);
            System.Text.Json.Nodes.JsonNode current = root;
            for (int i = 0; i < parts.Length - 1; i++)
            {
                var p = parts[i];
                if (p.Contains("["))
                {
                    var name = p.Substring(0, p.IndexOf('['));
                    var idxMatch = System.Text.RegularExpressions.Regex.Match(p, "\\[(\\d+)\\]");
                    int idx = idxMatch.Success ? int.Parse(idxMatch.Groups[1].Value) : -1;
                    if (current is System.Text.Json.Nodes.JsonObject obj)
                    {
                        current = obj[name];
                        if (idx >= 0)
                        {
                            if (current is System.Text.Json.Nodes.JsonArray arr)
                            {
                                if (idx >= 0 && idx < arr.Count) current = arr[idx]; else return false;
                            }
                            else return false;
                        }
                    }
                    else return false;
                }
                else
                {
                    if (current is System.Text.Json.Nodes.JsonObject obj)
                    {
                        current = obj[parts[i]];
                    }
                    else return false;
                }
            }
            var last = parts[parts.Length - 1];
            if (last.Contains("["))
            {
                var name = last.Substring(0, last.IndexOf('['));
                var idxMatch = System.Text.RegularExpressions.Regex.Match(last, "\\[(\\d+)\\]");
                int idx = idxMatch.Success ? int.Parse(idxMatch.Groups[1].Value) : -1;
                if (current is System.Text.Json.Nodes.JsonObject obj)
                {
                    var node = obj[name];
                    if (node is System.Text.Json.Nodes.JsonArray arr && idx >= 0 && idx < arr.Count)
                    {
                        arr.RemoveAt(idx);
                        return true;
                    }
                }
                return false;
            }
            else
            {
                if (current is System.Text.Json.Nodes.JsonObject obj)
                {
                    return obj.Remove(last);
                }
                return false;
            }
        }

        private void MergeNodes(System.Text.Json.Nodes.JsonNode target, System.Text.Json.Nodes.JsonNode source)
        {
            if (target is System.Text.Json.Nodes.JsonObject to && source is System.Text.Json.Nodes.JsonObject src)
            {
                foreach (var kv in src)
                {
                    to[kv.Key] = kv.Value;
                }
            }
            else if (target is System.Text.Json.Nodes.JsonArray ta && source is System.Text.Json.Nodes.JsonArray sa)
            {
                foreach (var it in sa) ta.Add(it);
            }
            else
            {
                // replace
                // nothing to do for immutable replacement in-place
            }
        }

        private void CollectPaths(System.Text.Json.Nodes.JsonNode node, string prefix, List<string> outPaths)
        {
            if (node is System.Text.Json.Nodes.JsonObject obj)
            {
                foreach (var kv in obj)
                {
                    var path = string.IsNullOrEmpty(prefix) ? kv.Key : prefix + "." + kv.Key;
                    outPaths.Add(path);
                    CollectPaths(kv.Value, path, outPaths);
                }
            }
            else if (node is System.Text.Json.Nodes.JsonArray arr)
            {
                for (int i = 0; i < arr.Count; i++)
                {
                    var path = prefix + "[" + i + "]";
                    outPaths.Add(path);
                    CollectPaths(arr[i], path, outPaths);
                }
            }
        }

        private class ExamplePerson
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public string Email { get; set; }
        }
    }
}
