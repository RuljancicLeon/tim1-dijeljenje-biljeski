FROM nginx:alpine
COPY *.html *.js *.css /usr/share/nginx/html/
COPY nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80
