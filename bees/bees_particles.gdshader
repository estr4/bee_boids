shader_type particles;

uniform sampler2D bees_data;
uniform vec2 scale = vec2(1.44);

float round_to_45(float f) {
	return (TAU/8.0) * floor((f * 8.0/TAU) + 0.5);
}

void process() {
	ivec2 pos_image_size = textureSize(bees_data, 0);

	ivec2 texel_pos = ivec2(int(mod(float(INDEX),float(pos_image_size.x))),
							int(float(INDEX)/float(pos_image_size.x)));

	vec4 bees_pos_rot = texelFetch(bees_data, texel_pos, 0);
	bees_pos_rot.b = round_to_45(bees_pos_rot.b);

	mat2 scale_rot_mat = mat2(vec2(cos(bees_pos_rot.b), sin(bees_pos_rot.b)), // First column
							  vec2(-sin(bees_pos_rot.b), cos(bees_pos_rot.b))); // Second column

	scale_rot_mat[0] *= scale.x;
	scale_rot_mat[1] *= scale.y;

	TRANSFORM[0].xy = scale_rot_mat[0];
	TRANSFORM[1].xy = scale_rot_mat[1];
	TRANSFORM[3].xy = vec2(bees_pos_rot.r, bees_pos_rot.g);
}
