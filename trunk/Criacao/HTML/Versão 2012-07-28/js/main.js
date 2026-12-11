	
	$(document).ready(function()
	{
//		mobile();
	
		var timer;

		$("header.top .login").mouseover(function()
		{
			$("header.top .login fieldset:hidden").fadeIn(300);

			window.clearTimeout(timer);

			$(this).mouseout(function()
			{
				window.clearTimeout(timer);
				timer = window.setTimeout(function()
				{
					$("header.top .login fieldset:visible").fadeOut(500);
					$("header.top .login").unbind("mouseout")

				}, 500);
			});		
		});

		boxSingleLine();		
	});

	function boxSingleLine()
	{
		$(".blockBox.singleLine.comparison .nav li a").click(function()
		{
			if( $(this).parent("li").hasClass("active") )
				return false

			$(this).parent("li").parent("ul").children(".active").removeClass().parent("ul").parent("div").children(".classificated.active").hide();
			$(this).parent("li").addClass("active").parent("ul").parent("div").children(".classificated:not(.active)").fadeIn(500);
		
			$(this).parent("li").addClass("active").parent("ul").parent("div").children(".classificated:hidden").removeClass("active");
			$(this).parent("li").addClass("active").parent("ul").parent("div").children(".classificated:visible").addClass("active");
		});	
	}

	function mobile()
	{
		$("header.top nav h2 a").click(function()
		{
			var title = $(this).parent("h2").text();
			var _this = this;

			$(this).parent("h2").parent("nav").addClass("active").children("ul").show().addClass("slideTop in").prepend('<p class="close"><a href="javascript:;">Fechar</a><p><h2>'+title+'</h2>');			
			$(this).parent("h2").parent("nav").children("ul").children("p.close").children("a").click(function()
			{
				$(_this).parent("h2").parent("nav").children("ul").removeClass("slideTop in").addClass("slideTop out");

				window.setInterval(function()
				{
					$(_this).parent("h2").parent("nav").removeClass("active").children("ul").removeClass("slideTop out").attr("style", "").children("h2").remove().next("p.close").remove();

				}, 1000);
			});
		});
	}
