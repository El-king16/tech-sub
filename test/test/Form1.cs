using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.Threading;
using System.Collections.Generic;

namespace CloudMessengerApp
{
    public partial class Form1 : Form
    {
        private const string BotToken = "8332641283:AAGOxRTik_EAhdJ87Wu6Ob0lQUcp5VvVY7g";
        private string ChatId = "";
        private long LastUpdateId = 0;
        private bool IsMonitoring = false;
        private CancellationTokenSource monitoringCts;

        private const string ApiUrl = "https://api.telegram.org/bot8332641283:AAGOxRTik_EAhdJ87Wu6Ob0lQUcp5VvVY7g/sendMessage";
        private const string GetUpdatesUrl = "https://api.telegram.org/bot8332641283:AAGOxRTik_EAhdJ87Wu6Ob0lQUcp5VvVY7g/getUpdates";
        private const string GetMeUrl = "https://api.telegram.org/bot8332641283:AAGOxRTik_EAhdJ87Wu6Ob0lQUcp5VvVY7g/getMe";

        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            textBoxMessage.KeyDown += TextBoxMessage_KeyDown;
            buttonSend.Click += ButtonSend_Click;
            buttonStartMonitoring.Click += ButtonStartMonitoring_Click;
            buttonStopMonitoring.Click += ButtonStopMonitoring_Click;
            buttonGetChatId.Click += ButtonGetChatId_Click;

            // Получаем информацию о боте
            await GetBotInfoAsync();

            // Пытаемся автоматически получить chat_id
            await GetChatIdAsync();
        }

        private async void ButtonGetChatId_Click(object sender, EventArgs e)
        {
            AddToLog("🔄 Обновление Chat ID...");
            await GetChatIdAsync();
        }

        private async Task GetBotInfoAsync()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var url = string.Format(GetMeUrl, BotToken);
                    var response = await client.GetAsync(url);
                    var responseString = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        using (JsonDocument doc = JsonDocument.Parse(responseString))
                        {
                            var result = doc.RootElement.GetProperty("result");
                            var botName = result.GetProperty("first_name").GetString();
                            var botUsername = result.GetProperty("username").GetString();

                            this.Invoke((MethodInvoker)delegate {
                                this.Text = $"Telegram Messenger - {botName} (@{botUsername})";
                                AddToLog($"✓ Бот: {botName} (@{botUsername})");
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AddToLog($"✗ Ошибка получения информации о боте: {ex.Message}");
            }
        }

        private async Task GetChatIdAsync()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var url = string.Format(GetUpdatesUrl, BotToken);
                    var response = await client.GetAsync(url);
                    var responseString = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        using (JsonDocument doc = JsonDocument.Parse(responseString))
                        {
                            var result = doc.RootElement.GetProperty("result");

                            if (result.GetArrayLength() > 0)
                            {
                                var lastMessage = result[result.GetArrayLength() - 1];
                                var updateId = lastMessage.GetProperty("update_id").GetInt64();
                                LastUpdateId = updateId + 1;

                                var message = lastMessage.GetProperty("message");
                                var chat = message.GetProperty("chat");
                                ChatId = chat.GetProperty("id").ToString();
                                var userName = chat.GetProperty("first_name").GetString();

                                AddToLog($"✓ Chat ID получен: {ChatId} (Пользователь: {userName})");
                                AddToLog("✓ Напишите сообщение боту чтобы увидеть его здесь");
                            }
                            else
                            {
                                AddToLog("✗ Сообщений не найдено. Напишите что-нибудь боту");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AddToLog($"✗ Ошибка получения chat_id: {ex.Message}");
            }
        }

        private async void StartMonitoring()
        {
            if (IsMonitoring) return;

            IsMonitoring = true;
            monitoringCts = new CancellationTokenSource();

            AddToLog("✓ Начало мониторинга сообщений...");

            try
            {
                while (!monitoringCts.Token.IsCancellationRequested)
                {
                    await CheckForNewMessages();
                    await Task.Delay(2000, monitoringCts.Token);
                }
            }
            catch (TaskCanceledException)
            {
                // Мониторинг остановлен
            }
            catch (Exception ex)
            {
                AddToLog($"✗ Ошибка мониторинга: {ex.Message}");
            }
            finally
            {
                IsMonitoring = false;
            }
        }

        private void StopMonitoring()
        {
            monitoringCts?.Cancel();
            AddToLog("✗ Мониторинг остановлен");
        }

        private async Task CheckForNewMessages()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var url = $"{string.Format(GetUpdatesUrl, BotToken)}?offset={LastUpdateId}&timeout=30";
                    var response = await client.GetAsync(url, monitoringCts.Token);
                    var responseString = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        using (JsonDocument doc = JsonDocument.Parse(responseString))
                        {
                            var result = doc.RootElement.GetProperty("result");

                            foreach (var update in result.EnumerateArray())
                            {
                                var updateId = update.GetProperty("update_id").GetInt64();
                                LastUpdateId = updateId + 1;

                                if (update.TryGetProperty("message", out JsonElement message))
                                {
                                    if (message.TryGetProperty("text", out JsonElement textElement))
                                    {
                                        var text = textElement.GetString();
                                        var chat = message.GetProperty("chat");
                                        var userName = chat.GetProperty("first_name").GetString();
                                        var messageTime = DateTimeOffset.FromUnixTimeSeconds(
                                            message.GetProperty("date").GetInt64()).ToLocalTime();

                                        // Обновляем ChatId если нужно
                                        var currentChatId = chat.GetProperty("id").ToString();
                                        if (ChatId != currentChatId)
                                        {
                                            ChatId = currentChatId;
                                            AddToLog($"✓ Новый Chat ID: {ChatId}");
                                        }

                                        // Отображаем полученное сообщение
                                        AddToLog($"[{messageTime:HH:mm:ss}] {userName}: {text}");

                                        // Обрабатываем команду /start
                                        if (text.Trim().ToLower() == "/start")
                                        {
                                            AddToLog("✓ Обнаружена команда /start - отправляем приветствие");
                                            await SendAutoResponseAsync(currentChatId, "😊 Добрый день! Напишите причину жалобы и с вами свяжется оператор");
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (!(ex is TaskCanceledException))
                {
                    AddToLog($"✗ Ошибка проверки сообщений: {ex.Message}");
                }
            }
        }

        private async Task SendAutoResponseAsync(string chatId, string message)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var url = string.Format(ApiUrl, BotToken);
                    var jsonContent = $"{{\"chat_id\": \"{chatId}\", \"text\": \"{EscapeJsonString(message)}\"}}";

                    var content = new StringContent(
                        jsonContent,
                        Encoding.UTF8,
                        "application/json"
                    );

                    AddToLog($"🤖 Автоответ: {message}");

                    var response = await client.PostAsync(url, content);

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        AddToLog($"✗ Ошибка отправки автоответа: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                AddToLog($"✗ Ошибка отправки автоответа: {ex.Message}");
            }
        }

        private async void TextBoxMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(textBoxMessage.Text))
            {
                e.SuppressKeyPress = true;
                await SendMessageAsync(textBoxMessage.Text);
                textBoxMessage.Clear();
            }
        }

        private async void ButtonSend_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBoxMessage.Text))
            {
                await SendMessageAsync(textBoxMessage.Text);
                textBoxMessage.Clear();
            }
        }

        private async void ButtonStartMonitoring_Click(object sender, EventArgs e)
        {
            if (!IsMonitoring)
            {
                _ = Task.Run(() => StartMonitoring());
            }
        }

        private void ButtonStopMonitoring_Click(object sender, EventArgs e)
        {
            if (IsMonitoring)
            {
                StopMonitoring();
            }
        }

        private async Task SendMessageAsync(string message)
        {
            if (string.IsNullOrEmpty(ChatId))
            {
                AddToLog("✗ Chat ID не установлен. Напишите боту сообщение сначала.");
                return;
            }

            try
            {
                using (var client = new HttpClient())
                {
                    var url = string.Format(ApiUrl, BotToken);
                    var jsonContent = $"{{\"chat_id\": \"{ChatId}\", \"text\": \"{EscapeJsonString(message)}\"}}";

                    var content = new StringContent(
                        jsonContent,
                        Encoding.UTF8,
                        "application/json"
                    );

                    AddToLog($"➤ Вы: {message}");

                    var response = await client.PostAsync(url, content);

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        AddToLog($"✗ Ошибка отправки: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                AddToLog($"✗ Ошибка отправки: {ex.Message}");
            }
        }

        private string EscapeJsonString(string input)
        {
            return input.Replace("\\", "\\\\")
                       .Replace("\"", "\\\"")
                       .Replace("\n", "\\n")
                       .Replace("\r", "\\r")
                       .Replace("\t", "\\t");
        }

        private void AddToLog(string message)
        {
            if (textBoxLog.InvokeRequired)
            {
                textBoxLog.Invoke(new Action<string>(AddToLog), message);
            }
            else
            {
                textBoxLog.AppendText($"{message}\r\n");
                textBoxLog.ScrollToCaret();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopMonitoring();
            monitoringCts?.Dispose();
        }
    }
}