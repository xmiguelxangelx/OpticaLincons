# Script para generar automáticamente todos los controladores CRUD
# Ejecutar en la carpeta del proyecto (donde está Optica.csproj)

$controllers = @(
    @{ Name = "ProveedoresController"; Model = "Proveedor" },
    @{ Name = "VentasController"; Model = "Venta" },
    @{ Name = "ComprasController"; Model = "Compra" },
    @{ Name = "CitasController"; Model = "Cita" },
    @{ Name = "HistoriaClinicaController"; Model = "HistoriaClinica" },
    @{ Name = "DiagnosticosController"; Model = "Diagnostico" }
)

foreach ($c in $controllers) {
    Write-Host "⚡ Generando $($c.Name)..."
    dotnet aspnet-codegenerator controller `
        -name $($c.Name) `
        -m $($c.Model) `
        -dc OpticaContext `
        --relativeFolderPath Controllers `
        --useDefaultLayout `
        --referenceScriptLibraries
}
