namespace web2.Config
{
    public class ApiResponse<T>
    {
        public int Status { get; private set; }
        public T? Data { get; private set; }

        private ApiResponse() { }

        // Método estático para criar o Builder
        public static Builder CreateBuilder() => new Builder();

        public class Builder
        {
            private readonly ApiResponse<T> _apiResponse;

            // Construtor interno para impedir o uso externo de "new Builder()"
            internal Builder()
            {
                _apiResponse = new ApiResponse<T>();
            }

            // Define o status da resposta
            public Builder WithStatus(int status)
            {
                _apiResponse.Status = status;
                return this;
            }

            // Define os dados da resposta
            public Builder WithData(T? data)
            {
                _apiResponse.Data = data;
                return this;
            }
            // Constrói e retorna a instância de ApiResponse<T>
            public ApiResponse<T> Build()
            {
                return _apiResponse;
            }
        }
    }

    // Especialização para o tipo 'void'
    public class ApiResponseVoid
    {
        public int Status { get; private set; }

        private ApiResponseVoid() { }
        public static ApiResponseVoidBuilder CreateBuilder() => new ApiResponseVoidBuilder();

        public class ApiResponseVoidBuilder
        {
            private readonly ApiResponseVoid _apiResponseVoid;

            internal ApiResponseVoidBuilder()
            {
                _apiResponseVoid = new ApiResponseVoid();
            }

            public ApiResponseVoidBuilder WithStatus(int status)
            {
                _apiResponseVoid.Status = status;
                return this;
            }

            public ApiResponseVoid Build()
            {
                return _apiResponseVoid;
            }
        }
    }
}
