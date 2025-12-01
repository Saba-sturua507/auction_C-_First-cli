using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject_C__console_Saba_Sturua.Services.Operations
{
    internal class EveryOperationResult<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        public EveryOperationResult(bool success,string message,T data)
        {
            this.IsSuccess = success;
            this.Message = message;
            this.Data = data;
        }

        public EveryOperationResult() { }

        public static EveryOperationResult<T> GoodCall(T data,string message)
        {
            return new EveryOperationResult<T>(true,message,data);
        }

        public static EveryOperationResult<T> BadCall(string message)
        {
            return new EveryOperationResult<T>(false,message,default);
        }

    }
}
