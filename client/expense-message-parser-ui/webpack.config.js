const path = require('path')
const HtmlWebpackPlugin = require('html-webpack-plugin')
const Dotenv = require('dotenv-webpack')

module.exports = (_env, argv) => {
  const isProduction = argv.mode === 'production'

  return {
    entry: './src/main.tsx',
    output: {
      path: path.resolve(__dirname, 'dist'),
      filename: 'assets/[name].[contenthash].js',
      clean: true,
    },
    resolve: {
      extensions: ['.tsx', '.ts', '.js'],
    },
    module: {
      rules: [
        {
          test: /\.tsx?$/,
          use: {
            loader: 'ts-loader',
            // tsconfig.json sets noEmit for the standalone `tsc --noEmit` type-check
            // step; ts-loader needs actual emit to hand webpack the compiled output.
            options: { compilerOptions: { noEmit: false } },
          },
          exclude: /node_modules/,
        },
        {
          test: /\.css$/,
          use: ['style-loader', 'css-loader'],
        },
      ],
    },
    plugins: [
      new HtmlWebpackPlugin({
        template: './index.html',
      }),
      // Only .env.development exists in this project (no separate production API target);
      // systemvars lets real environment variables override it when one is needed.
      new Dotenv({
        path: '.env.development',
        safe: false,
        systemvars: true,
        defaults: false,
      }),
    ],
    devServer: {
      port: 5173,
      historyApiFallback: true,
      open: false,
    },
    devtool: isProduction ? 'source-map' : 'eval-source-map',
  }
}
