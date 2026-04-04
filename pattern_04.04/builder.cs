using System;
using System.Collections.Generic;

namespace Patern
{
    // Класс Computer
    class Computr
    {
        public string Cpu { get; set; } = "";
        public int RamGb { get; set; }
        public int StorageGb { get; set; }
        public bool HasGpu { get; set; }
        public string OperatingSystem { get; set; } = "";
    }

    // Builder для Computer
    class ComputerBuilder
    {
        private Computr _computer = new Computr();

        public ComputerBuilder WithCpu(string cpu)
        {
            _computer.Cpu = cpu;
            return this;
        }

        public ComputerBuilder WithRam(int ramGb)
        {
            _computer.RamGb = ramGb;
            return this;
        }

        public ComputerBuilder WithStorage(int storageGb)
        {
            _computer.StorageGb = storageGb;
            return this;
        }

        public ComputerBuilder WithGpu(bool hasGpu)
        {
            _computer.HasGpu = hasGpu;
            return this;
        }

        public ComputerBuilder WithOperatingSystem(string os)
        {
            _computer.OperatingSystem = os;
            return this;
        }

        public Computr Build()
        {
            if (string.IsNullOrEmpty(_computer.Cpu) || _computer.RamGb <= 0 || _computer.StorageGb <= 0)
            {
                throw new InvalidOperationException("Неверные данные для компьютера: CPU не может быть пустым, RAM и Storage должны быть больше 0.");
            }
            return _computer;
        }
    }

    // Класс HttpRequest
    class HttpRequest
    {
        public string Url { get; set; } = "";
        public string Method { get; set; } = "";
        public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
        public string Body { get; set; } = "";
        public int TimeoutSeconds { get; set; }
    }

    // Builder для HttpRequest
    class HttpRequestBuilder
    {
        private HttpRequest _request = new HttpRequest();

        public HttpRequestBuilder WithUrl(string url)
        {
            _request.Url = url;
            return this;
        }

        public HttpRequestBuilder WithMethod(string method)
        {
            _request.Method = method;
            return this;
        }

        public HttpRequestBuilder AddHeader(string key, string value)
        {
            _request.Headers[key] = value;
            return this;
        }

        public HttpRequestBuilder WithBody(string body)
        {
            _request.Body = body;
            return this;
        }

        public HttpRequestBuilder WithTimeout(int seconds)
        {
            _request.TimeoutSeconds = seconds;
            return this;
        }

        public HttpRequest Build()
        {
            if (string.IsNullOrEmpty(_request.Url) || string.IsNullOrEmpty(_request.Method))
            {
                throw new InvalidOperationException("Неверные данные для HTTP запроса: URL и Method не могут быть пустыми.");
            }
            return _request;
        }
    }
}