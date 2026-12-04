"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
const core_1 = require("@nestjs/core");
const path_1 = require("path");
const app_module_1 = require("./app.module");
const helpers_1 = require("./helpers");
async function bootstrap() {
    const app = await core_1.NestFactory.create(app_module_1.AppModule);
    app.useStaticAssets((0, path_1.join)(__dirname, '..', 'public'));
    app.setBaseViewsDir((0, path_1.join)(__dirname, '..', 'views'));
    app.setViewEngine('ejs');
    (0, helpers_1.registerHelpers)(app.getHttpAdapter().getInstance());
    await app.listen(process.env.PORT || 3000);
    console.log('Bushido web → http://localhost:3000');
}
bootstrap();
