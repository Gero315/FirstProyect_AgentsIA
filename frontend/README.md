# Frontend de Tickets de soporte

Aplicación Angular (componentes standalone y signals) que consume la API del backend.

La documentación general del proyecto, requisitos y orden de arranque están en el [`README.md`](../README.md) de la raíz.

## Comandos

Desde esta carpeta (`frontend/`):

```bash
npm install --legacy-peer-deps   # instala dependencias
npm start                        # servidor de desarrollo en http://localhost:4200
npm run build                    # compilación de producción en dist/
```

En desarrollo, el proxy (`proxy.conf.json`) reenvía `/api` a `http://localhost:5080`, por lo que el backend debe estar levantado para ver los tickets.
