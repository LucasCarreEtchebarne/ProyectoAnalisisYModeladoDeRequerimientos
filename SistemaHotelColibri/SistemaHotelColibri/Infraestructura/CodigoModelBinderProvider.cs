using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using SistemaHotelColibri.Abstract.Comun;

namespace SistemaHotelColibri.Infraestructura;

public class CodigoModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        var metadata = context.Metadata;
        var tipoBase = Nullable.GetUnderlyingType(metadata.ModelType) ?? metadata.ModelType;
        var nombre = metadata.ParameterName;
        if ((tipoBase != typeof(int) && tipoBase != typeof(long))
            || metadata.MetadataKind != ModelMetadataKind.Parameter
            || nombre == null
            || !(nombre == "id" || (nombre.Length > 2 && nombre.StartsWith("id", StringComparison.Ordinal) && char.IsUpper(nombre[2]))))
        {
            return null;
        }

        var predeterminado = new SimpleTypeModelBinder(metadata.ModelType, context.Services.GetRequiredService<ILoggerFactory>());
        return new CodigoModelBinder(predeterminado, tipoBase);
    }
}

public class CodigoModelBinder : IModelBinder
{
    private readonly IModelBinder _predeterminado;
    private readonly Type _tipo;

    public CodigoModelBinder(IModelBinder predeterminado, Type tipo)
    {
        _predeterminado = predeterminado;
        _tipo = tipo;
    }

    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var valor = bindingContext.ValueProvider.GetValue(bindingContext.ModelName).FirstValue;
        if (Codigos.TryObtenerId(valor, out var id))
        {
            bindingContext.Result = ModelBindingResult.Success(_tipo == typeof(int) ? (object)(int)id : (object)id);
            return Task.CompletedTask;
        }

        return _predeterminado.BindModelAsync(bindingContext);
    }
}
