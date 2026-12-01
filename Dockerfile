FROM nginx:alpine
COPY index.html app.js styles.css courses.html courses.js courses.css lectures.html lectures.js lectures.css /usr/share/nginx/html/
EXPOSE 80
