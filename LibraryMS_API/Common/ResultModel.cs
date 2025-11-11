namespace LibraryMS_API.Common
{
    public class ResultModel
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public int RecordCount { get; set; }
        public object Header { get; set; }
        public object Data { get; set; }
        public object ExtraInfo { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }
        public ResultModel(int code = 0, string message = "", object data = null, int reccount = 0, object header = null, object extraInfo = null)
        {
            Code = code;
            Message = message;
            RecordCount = reccount;
            Data = data;
            Header = header;
            ExtraInfo = extraInfo;

        }
        //   public Result result { get; set; }
        public Result GetFormatObject()
        {
            return new Result
            {
                status = new Status
                {
                    code = Code,
                    message = Message
                },
                data = Data ?? ""
            };
        }
        public class Result
        {
            public Status status { get; set; }
            public object data { get; set; }
        }
        public class Status
        {
            public int code { get; set; }
            public string message { get; set; }
        }

        public static explicit operator Task(ResultModel v)
        {
            throw new NotImplementedException();
        }

    }
}
