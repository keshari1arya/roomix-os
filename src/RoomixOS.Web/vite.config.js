import { defineConfig } from 'vite';

export default defineConfig({
    optimizeDeps: {
        exclude: [
            // Exclude problematic dependencies that cause optimization errors
            'chunk-KZCQUITD.js',
            'chunk-N4XIEAHL.js',
            // Common problematic packages
            '@amcharts/amcharts5',
            '@amcharts/amcharts5-geodata',
            'polylabel',
            'v8-compile-cache',
            'fsevents',
            'chokidar',
            // Additional problematic packages from your dependencies
            'ngx-owl-carousel-o',
            'ngx-permissions',
            'ngx-scrollbar',
            'ngx-toastr',
            'ngx-editor',
            'ngx-highlightjs',
            'ngx-dropzone',
            'ngx-pagination',
            'ng2-search-filter',
            'angular-calendar',
            'angular-feather',
            'angular-tabler-icons',
            'apexcharts',
            'ng-apexcharts',
            'highlight.js',
            'ngx-scrollbar'
        ],
        include: [
            // Explicitly include Angular packages
            '@angular/core',
            '@angular/common',
            '@angular/forms',
            '@angular/router',
            '@angular/platform-browser',
            '@angular/platform-browser-dynamic',
            '@angular/material',
            '@angular/cdk',
            '@angular/animations',
            '@ngrx/store',
            '@ngrx/effects',
            '@ngrx/store-devtools',
            '@ngrx/component',
            '@ngrx/entity',
            '@ngx-translate/core',
            '@ngx-translate/http-loader',
            'rxjs',
            'zone.js'
        ]
    },
    build: {
        rollupOptions: {
            external: [
                // External packages that shouldn't be bundled
                'fsevents',
                'chokidar',
                'polylabel'
            ]
        }
    },
    server: {
        // Improve development server performance
        hmr: {
            overlay: false
        }
    },
    // Additional Vite optimizations for Angular
    esbuild: {
        target: 'es2020'
    },
    define: {
        // Global constants
        'process.env.NODE_ENV': JSON.stringify(process.env.NODE_ENV || 'development')
    }
});
