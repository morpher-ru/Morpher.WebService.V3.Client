namespace Morpher.WebService.V3.Client.UnitTests
{
    using System;
    using System.IO;
    using System.Net;
    using System.Net.Sockets;
    using System.Threading.Tasks;

    internal static class WebResponseMock
    {
        private static readonly TimeSpan ReplyTimeout = TimeSpan.FromSeconds(10);

        public static WebResponse CreateWebResponse(HttpStatusCode httpStatus, MemoryStream responseObject)
        {
            var l = new TcpListener(IPAddress.Loopback, 0);
            l.Start();
            int port = ((IPEndPoint)l.LocalEndpoint).Port;
            l.Stop();

            // Create a listener.
            string prefix = "http://localhost:" + port + "/";
            var listener = new HttpListener();
            listener.Prefixes.Add(prefix);
            listener.Start();
            try
            {
                var reply = new TaskCompletionSource<bool>();

                listener.BeginGetContext((ar) =>
                {
                    // An exception escaping this thread-pool callback would crash the test process,
                    // so it is handed over to the calling test instead.
                    try
                    {
                        HttpListenerContext context = listener.EndGetContext(ar);

                        // Obtain a response object.
                        HttpListenerResponse response = context.Response;

                        response.StatusCode = (int)httpStatus;

                        // Construct a response.
                        if (responseObject != null)
                        {
                            byte[] buffer = responseObject.ToArray();

                            // Get a response stream and write the response to it.
                            Stream output = response.OutputStream;
                            output.Write(buffer, 0, buffer.Length);
                        }

                        response.Close();
                        reply.TrySetResult(true);
                    }
                    catch (Exception e)
                    {
                        reply.TrySetException(e);
                    }
                }, null);

                WebResponse webResponse;
                WebException requestError = null;
                try
                {
                    WebRequest request = WebRequest.Create(prefix);
                    request.Timeout = 30000;
                    webResponse = request.GetResponse();
                }
                catch (WebException e)
                {
                    webResponse = e.Response;
                    requestError = e;
                }

                // GetResponse can return as soon as the headers arrive, while the callback
                // is still working. Wait for it before the listener is stopped.
                if (Task.WaitAny(new Task[] { reply.Task }, ReplyTimeout) < 0)
                {
                    throw new TimeoutException(
                        "The mock HTTP listener did not finish its reply within " + ReplyTimeout.TotalSeconds +
                        " seconds. Either no request reached it or the reply hung.", requestError);
                }

                if (reply.Task.IsFaulted)
                {
                    Exception replyError = reply.Task.Exception.GetBaseException();
                    throw new InvalidOperationException(
                        "The mock HTTP listener failed to reply: " + replyError.Message, replyError);
                }

                if (webResponse == null)
                {
                    throw new InvalidOperationException(
                        "The request to the mock HTTP listener got no response.", requestError);
                }

                return webResponse;
            }
            finally
            {
                listener.Stop();
            }
        }
    }
}
