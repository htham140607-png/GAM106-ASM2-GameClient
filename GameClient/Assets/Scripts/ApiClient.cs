using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public sealed class ApiClient : MonoBehaviour
{
    [SerializeField] private string baseUrl = "http://localhost:5087";

    public string Token { private get; set; }

    public readonly struct Reply
    {
        public Reply(long status, string text, string error)
        {
            Status = status;
            Text = text;
            Error = error;
        }

        public long Status { get; }
        public string Text { get; }
        public string Error { get; }
        public bool Success => Error == null;
    }

    public IEnumerator Send(string method, string path, string json, Action<Reply> complete)
    {
        var url = baseUrl.TrimEnd('/') + path;
        using var request = method == "GET"
            ? UnityWebRequest.Get(url)
            : UnityWebRequest.Post(url, json ?? "{}", "application/json");

        request.timeout = 10;
        if (!string.IsNullOrEmpty(Token))
            request.SetRequestHeader("Authorization", "Bearer " + Token);

        yield return request.SendWebRequest();

        var status = request.responseCode;
        var text = request.downloadHandler.text;
        if (request.result == UnityWebRequest.Result.Success)
        {
            complete(new Reply(status, text, null));
            yield break;
        }

        if (request.result == UnityWebRequest.Result.ConnectionError)
        {
            complete(new Reply(status, text, "Không kết nối được máy chủ API. Hãy kiểm tra BE đã chạy chưa."));
            yield break;
        }

        string message = null;
        if (!string.IsNullOrWhiteSpace(text))
        {
            try { message = JsonUtility.FromJson<ErrorDto>(text)?.message; }
            catch (ArgumentException) { }
        }
        complete(new Reply(status, text, string.IsNullOrWhiteSpace(message) ? $"Lỗi {status}" : message));
    }
}

