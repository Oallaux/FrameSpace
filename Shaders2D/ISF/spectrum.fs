/*{
  "ISFVSN": "2.0",
  "CATEGORIES": [
    "Stylize"
  ],
  "CREDIT": "FrameSpace",
  "DESCRIPTION": "Refract image A through height B. Dispersion separates the rainbow bands in prismatic glass. Amount zero gives clear glass, angle turns the light.",
  "INPUTS": [
    {
      "NAME": "inputImage",
      "TYPE": "image"
    },
    {
      "NAME": "surfaceImage",
      "TYPE": "image"
    },
    {
      "NAME": "fsScale",
      "TYPE": "float",
      "MIN": 0.25,
      "MAX": 4,
      "DEFAULT": 1
    },
    {
      "NAME": "fsAmount",
      "TYPE": "float",
      "MIN": 0,
      "MAX": 1,
      "DEFAULT": 0.84
    },
    {
      "NAME": "fsRate",
      "TYPE": "float",
      "MIN": -2,
      "MAX": 2,
      "DEFAULT": 0.69
    },
    {
      "NAME": "fsAngle",
      "TYPE": "float",
      "MIN": -180,
      "MAX": 180,
      "DEFAULT": 0
    },
    {
      "NAME": "fsVariation",
      "TYPE": "float",
      "MIN": 0,
      "MAX": 9999,
      "DEFAULT": 71
    },
    {
      "NAME": "fsHeight",
      "TYPE": "float",
      "MIN": 0,
      "MAX": 3,
      "DEFAULT": 1
    },
    {
      "NAME": "fsShadow",
      "TYPE": "color",
      "DEFAULT": [
        0.03529,
        0.07451,
        0.18431,
        1
      ]
    },
    {
      "NAME": "fsMid",
      "TYPE": "color",
      "DEFAULT": [
        0.14118,
        0.27059,
        0.67451,
        1
      ]
    },
    {
      "NAME": "fsLight",
      "TYPE": "color",
      "DEFAULT": [
        1,
        0.45098,
        0.32549,
        1
      ]
    },
    {
      "NAME": "fsPaper",
      "TYPE": "color",
      "DEFAULT": [
        1,
        0.92941,
        0.8,
        1
      ]
    }
  ]
}*/
// FrameSpace • spectrum • fragment pass
#define S fsScale
#define K fsAmount
#define T (TIME * fsRate)
#define seed (fsVariation * 0.0713)
#define depth fsHeight
#define c0 fsShadow.rgb
#define c1 fsMid.rgb
#define c2 fsLight.rgb
#define c3 fsPaper.rgb

float sat(float x){return clamp(x,0.,1.);}
float lum(vec3 c){return dot(c,vec3(.27,.59,.14));}
float energy(vec3 c){return max(c.r,max(c.g,c.b));}
float val(vec3 c){return .65*lum(c)+.35*energy(c);}
vec2 perp(vec2 v){return vec2(-v.y,v.x);}
vec2 dir(float a){return vec2(cos(a),sin(a));}
mat2 rot(float a){vec2 r=dir(a);return mat2(r,perp(r));}
vec2 unit(vec2 v){return v*inversesqrt(.000001+dot(v,v));}
float hash(vec2 z){
 vec3 w=fract(z.xyx*vec3(.1031,.103,.0973));
 w+=dot(w,w.yxz+33.33);return fract((w.x+w.y)*w.z);
}
vec2 rnd(vec2 p){return vec2(hash(p),hash(p+vec2(49.57,8.21)));}
float noise(vec2 p){
 vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);
 return mix(mix(hash(i),hash(i+vec2(1,0)),f.x),mix(hash(i+vec2(0,1)),hash(i+1.),f.x),f.y);
}
float fbm(vec2 p){
 float f=0.;
 for(int j=0;j<5;j++){
  f+=noise(p)*exp2(-float(j+1));p=mat2(1.56,-1.37,1.37,1.56)*p+vec2(7.2,4.8);
 }
 return f;
}
vec2 tide(vec2 x,float t){
 vec2 z=x+vec2(.157*t,-.22*t);
 vec2 n=vec2(noise(z+.28*t),noise(z.yx+5.3))-.5;
 return n+.36*(vec2(noise(z*2.6+2.*n+2.),noise(z*3.17-1.5*n))-.5);
}
vec3 ramp(float u){
 u=sat(u);
 return mix(mix(c0,c1,smoothstep(.015,.425,u)),mix(c2,c3,smoothstep(.66,.99,u)),smoothstep(.33,.77,u));
}
vec3 A(vec2 v){return IMG_NORM_PIXEL(inputImage,clamp(vec2(v.x,1.0-v.y),0.0,1.0)).rgb;}
vec3 B(vec2 v){return IMG_NORM_PIXEL(surfaceImage,clamp(vec2(v.x,1.0-v.y),0.0,1.0)).rgb;}
float V(vec2 v){return val(A(v));}
vec2 surfaceSlope(vec2 v,vec2 pitch){
 vec2 dx=vec2(pitch.x,0.),dy=vec2(0.,pitch.y);
 return vec2(val(B(v+dx))-val(B(v-dx)),val(B(v+dy))-val(B(v-dy)));
}
vec3 diffuseInk(vec2 v,vec2 r){
 vec3 pigment=.2*A(v);
 for(int j=0;j<8;++j){
   float z=float(j);
   pigment+=.1*A(v+r*dir(2.4*z)*sqrt(.12+z*.11));
 }
 return pigment;
}
void main(){
 vec2 u=vec2(isf_FragNormCoord.x,1.-isf_FragNormCoord.y);
 vec2 px=1./RENDERSIZE, metric=vec2(RENDERSIZE.x/RENDERSIZE.y,1.);
 float ang=radians(fsAngle);
 vec2 p=rot(-ang)*((u-.5)*metric)/S;
 vec2 q=p+vec2(seed,seed*.719);
 vec3 a=A(u),b=B(u);
 float x=val(a),y=val(b);
 vec3 c=vec3(0.);
 
 float pitch=max(1.15*px.y,.0027*clamp(S,.55,2.));
 vec2 dh=surfaceSlope(u,vec2(pitch)/metric)*(.5/pitch);
 vec3 nn=normalize(vec3(-dh*(.062*depth),1.));
 vec3 refl=reflect(vec3(0.,0.,-1.),nn);
 float grazing=1.-nn.z;
 float live=smoothstep(.001,.078,y+.45*grazing);
 vec2 lamp=dir(ang+.28*sin(.39*T+.79*seed));
 vec2 studio=vec2(dot(lamp,refl.xy),dot(perp(lamp),refl.xy));
 vec2 pos=(u-.5)*metric;

 // A finite glass slab with a narrow reflected strip, a split band
 // of transmitted light, and a much dimmer second internal reflection.
 float h=sat(y);
 float fres=.043+.957*pow(grazing,5.);
 float slit=studio.x+.27*refl.z+.39*dot(pos,lamp)+.136*sin(T*.43+seed)-.32;
 float slitAA=min(.12,.44*fwidth(slit));
 float width=.084+slitAA;
 float split=K*(.48+.44*sqrt(max(0.,grazing))+.11*h);
 float gloss=exp(-abs(studio.y-.56+.24*refl.z)*24.);
 float rim=exp(-abs(studio.x+.79+.16*refl.z)*66.);
 float flag=.38*smoothstep(.42,.49,studio.y+.23*studio.x) + .19*smoothstep(.53,.68,-studio.x);
 float slab=(.045+.132*h)*min(S,2.4);
 
 vec3 weight=vec3(0.),sum=vec3(0.);
 for(int j=0;j<9;j++){
   float band=float(j)*.125;
   vec3 response=clamp(1.25-abs(vec3(band)-vec3(.103,.487,.89))*vec3(3.82,3.27,3.42),0.,1.);
   response.r+=.28*smoothstep(.8,1.,band);
   weight+=response;
   float shift=band*(.63+.37*band)-.45;

   vec3 ray=refract(vec3(0.,0.,-1.),nn,1./(1.49+.248*K*shift));
   vec2 tc=u+ray.xy*(slab/max(.2,-ray.z))/metric;
   // Fold a ray at the sampling border. Clamping it creates long bars
   // of the edge pixel when a curved pane reaches the edge of a scene.
   tc=1.-abs(mod(tc,2.)-1.);
   vec3 light=A(tc);
   float dist=slit+shift*split;
   float w=dist/width;
   float bandLight=exp(-w*w)+.22*exp(-.094*w*w);
   float side=studio.y+.54+.23*studio.x-.37*split*shift;
   float second=exp(-abs(side)*27.);
   vec3 transmit=light*light*(1.-flag)*(.84-.34*grazing);
   vec3 incident=vec3((.084/width)*(.2+2.31*K)*bandLight*(.26+.74*sqrt(max(0.,1.-nn.z*nn.z)))+
                       (.09+.38*K)*second);
   sum+=response*(transmit+incident);
 }
 vec3 glass=sum/weight;
 vec3 cards=mix(c0,c2,.16+.32*h)+c3*(.46*gloss+.34*rim);
 glass=glass*(1.-.67*fres)+cards*cards*(.12+.88*fres);
 glass+=vec3(.49*gloss+.41*rim+.41*fres);
 c=mix(a,sqrt(max(glass,vec3(0.))),live);
 gl_FragColor=vec4(clamp(c,0.,4.),1.);
}
