using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.CognitiveServices.Speech;
using RestSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Teaching_Software
{
    public partial class Form2 : Form
    {
        private static string apiKey;
        private static string apiUrl;
        private static string heyGenApiKey;

        public Form2()
        {
            InitializeComponent();
            apiUrl = "https://api.murf.ai/v1/speech/generate";
            apiKey = "ap2_0522a105-ae67-42b8-91c1-6c348956d96e";
            heyGenApiKey = "MGE2NWFhZWRkYjNjNDU1NmE4ODQzNjRkYWE1YzYzODEtMTc1OTQ3OTYwNw==";
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            selectFile();
        }


        public static async Task<byte[]> GenerateSpeech(string text, string voice = "en-US-natalie", string format = "mp3")
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("api-key", apiKey);

                var requestBody = new
                {
                    voiceId = voice,
                    text = text,
                    format = format
                };

                var generateResponse = await client.PostAsJsonAsync(apiUrl, requestBody);

                if (generateResponse.IsSuccessStatusCode)
                {
                    string jsonString = await generateResponse.Content.ReadAsStringAsync();

                    MurfResponse murfData;
                    try
                    {
                        murfData = JsonSerializer.Deserialize<MurfResponse>(jsonString);
                    }
                    catch (JsonException ex)
                    {
                        throw new InvalidOperationException($"Failed to deserialize Murf API response: {jsonString}", ex);
                    }

                    if (string.IsNullOrEmpty(murfData?.AudioFile))
                    {
                        throw new InvalidOperationException("Murf API response was successful but did not contain an 'audioFile' URL.");
                    }

                    using (HttpClient downloadClient = new HttpClient())
                    {
                        byte[] audioBytes = await downloadClient.GetByteArrayAsync(murfData.AudioFile);
                        return audioBytes;
                    }
                }
                else
                {
                    throw new HttpRequestException(
                        $"Murf API Error: {generateResponse.StatusCode} - {await generateResponse.Content.ReadAsStringAsync()}"
                    );
                }
            }
        }

        private void selectFile()
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Text Files (*.txt)|*.txt|PDF Files (*.pdf)|*.pdf|PowerPoint Files (*.pptx)|*.pptx";
                openFileDialog.Title = "Select Lecture Notes";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFile = openFileDialog.FileName;
                    button1.Text = System.IO.Path.GetFileName(selectedFile);

                    string ext = System.IO.Path.GetExtension(selectedFile).ToLower();
                    switch (ext)
                    {
                        case ".txt":
                            string textContent = System.IO.File.ReadAllText(selectedFile);
                            richTextBox1.Text = textContent;
                            break;

                        case ".pdf":
                            richTextBox1.Text = "PDF selected: " + System.IO.Path.GetFileName(selectedFile) + "\nText preview not implemented here.";
                            break;

                        case ".pptx":
                            richTextBox1.Text = "PowerPoint selected: " + System.IO.Path.GetFileName(selectedFile) + "\nText preview not implemented here.";
                            break;

                        default:
                            MessageBox.Show("Unsupported file type.");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting file: " + ex.Message);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private async void play(string text)
        {
            try
            {
                byte[] audioFile = await GenerateSpeech(text);
                AudioPlayer.PlayAudio(audioFile);
                try
                {
                    string videoId = await StartVideoGenerationAsync(text);
                    string videoUrl = await GetVideoUrlAsync(videoId);
                    string savePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "heygen_video.mp4"
                     );

                    await DownloadAndPlayVideoAsync(videoUrl, savePath);
                    MessageBox.Show("Video ready and played!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        private async Task<string> StartVideoGenerationAsync(string text)
        {
            try
            {
                var options = new RestClientOptions("https://api.heygen.com/v2/video/generate");
                var client = new RestClient(options);
                var request = new RestRequest("");

                request.AddHeader("accept", "application/json");
                request.AddHeader("x-api-key", heyGenApiKey);
                string jsonBody = $@"
                    {{
                      ""video_inputs"": [
                        {{
                          ""character"": {{
                            ""type"": ""avatar"",
                            ""avatar_id"": ""Daisy-inskirt-20220818"",
                            ""avatar_style"": ""normal""
                          }},
                          ""voice"": {{
                            ""type"": ""text"",
                            ""input_text"": ""{text}"",
                            ""voice_id"": ""2d5b0e6cf36f460aa7fc47e3eee4ba54""
                          }},
                          ""background"": {{
                            ""type"": ""color"",
                            ""value"": ""#008000""
                          }}
                        }}
                      ],
                      ""dimension"": {{
                        ""width"": 1280,
                        ""height"": 720
                      }}
                    }}";

                request.AddStringBody(jsonBody, DataFormat.Json);

                var response = await client.PostAsync<HeyGenResponse>(request);

                if (response == null || response.data == null)
                    throw new Exception("Failed to start video generation.");

                return response.data.video_id; 
            }
            catch(Exception ex)
            {
                MessageBox.Show("ye le error-"+ex.Message);
                return null;
            }
        }

        private async Task<string> GetVideoUrlAsync(string videoId)
        {
            try
            {
                var client = new RestClient($"https://api.heygen.com");
                var request = new RestRequest($"/v1/video_status.get?video_id={videoId}");
                request.AddHeader("accept", "application/json");
                request.AddHeader("x-api-key", heyGenApiKey);

                while (true)
                {
                    var response = await client.GetAsync(request);

                    if (!response.IsSuccessful)
                        throw new Exception($"Error fetching video status: {response.Content}");

                    dynamic json = Newtonsoft.Json.JsonConvert.DeserializeObject(response.Content);
                    string status = json.data.status.ToString();

                    if (status == "completed")
                    {
                        string videoUrl = json.data.video_url.ToString();
                        return videoUrl; 
                    }
                    else if (status == "failed")
                    {
                        throw new Exception("Video generation failed.");
                    }

                    await Task.Delay(5000); 
                }
            }
            catch(Exception e)
            {
                MessageBox.Show("phirse error-"+e.Message);
                return null;
            }
        }

        private async Task DownloadAndPlayVideoAsync(string videoUrl, string savePath)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    byte[] videoBytes = await client.GetByteArrayAsync(videoUrl);
                    System.IO.File.WriteAllBytes(savePath, videoBytes);
                }

             
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = savePath,
                    UseShellExecute = true
                });
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            play(richTextBox1.Text);
        }
    }
}
