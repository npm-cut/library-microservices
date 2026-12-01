#!/bin/bash
set -e
# Copia el codigo para no mezclar bin/obj de Linux con los de Windows
cp -r /src/services /work
dotnet tool install --global dotnet-ef
export PATH="$PATH:/root/.dotnet/tools"
for par in identidad:IdentidadDB catalogo:CatalogoDB prestamos:PrestamosDB reservas:ReservasDB multas:MultasDB notificaciones:NotificacionesDB; do
  api="${par%%:*}"
  db="${par##*:}"
  echo "== Migrando $api ($db)"
  cd "/work/$api/Biblioteca.${api^}"
  ConnectionStrings__MiConexion="Server=sqlserver;Database=$db;User Id=sa;Password=$SA_PASSWORD;TrustServerCertificate=True" dotnet ef database update
done
echo "Listo: las 6 bases estan al dia."